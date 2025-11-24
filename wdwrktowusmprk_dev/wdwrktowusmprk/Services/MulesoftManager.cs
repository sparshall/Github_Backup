using EA.Email.Validation;
using EA.FileIO.Extensions;
using EA.Mulesoft;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Workers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Net.Mail;
using wdwrktowusmprk.Data;
using wdwrktowusmprk.Models;
using wdwrktowusmprk.Options;


namespace wdwrktowusmprk.Services
{
    public class MulesoftManager : IMulesoftManager
    {
        private readonly IntDbContext _dbContext;
        private readonly IWorkerProvider _workerProvider;
        private readonly IIntegrationDatabaseWrapper _integrationDatabaseWrapper;
        private readonly ILogger _logger;
        private readonly DRATaskOptions _draTaskOptions;     
        private string? correlationId;

        public MulesoftManager(IWorkerProvider workerProvider, 
                                IIntegrationDatabaseWrapper integrationDatabaseWrapper,
                                IntDbContext dbContext,
                                ILogger<MulesoftManager> logger,                     
                                IOptions<DRATaskOptions> dRATaskOptions
                                )
                            {
                                _workerProvider = workerProvider;
                                _integrationDatabaseWrapper = integrationDatabaseWrapper;
                                _dbContext = dbContext;
                                _logger = logger;                          
                                _draTaskOptions = dRATaskOptions.Value;
                            }

        public string? CorrelationId
        {
            get { return correlationId; }
            set
            {
                correlationId = value;
                _workerProvider.SetCorrelationId(value);
            }
        }

        #region [ ==== Worker Logic =======]
        public async Task<int> GetAllWorkersAsync(List<ValidationError> validationError, DateTimeOffset? LastRunDatetime)
        {
            var DRAId = _draTaskOptions.TaskID;

            var mulesoftToParking = new List<WorkerToWUSMParking>();
            var responseValue = 0;

            var options = new WorkerRequestOptions
            {
                Sections = new List<SectionType>
                    {
                         SectionType.Personal,
                         SectionType.Employment,
                         SectionType.Organizations
                    },
                UseBulkEndPoint = true,
                DeltaFrom = LastRunDatetime,
                IncludeTerminationData = true,
                DeltaTo = DateTimeOffset.UtcNow
            };

            responseValue = await _workerProvider.GetWorkersAsync(options, _dbContext);

            const int PAGE_SIZE = 250;


            if (responseValue >= 0)
            {
                var workerCount = _dbContext.Workers.Count();
                if (workerCount <= 0)
                {
                    return 0;
                }
                var totalPages = Math.Floor((workerCount + PAGE_SIZE - 1f) / PAGE_SIZE);
                for (var page = 0; page < totalPages; page++)
                {
                    var mulesoftWorkerData = _dbContext.Workers
                        .Skip(page * PAGE_SIZE)
                        .Take(PAGE_SIZE)
                        .Include(n => n.Name)
                        .Include(p => p.Contact.PhoneNumbers)

                        .Include(e => e.Contact.EmailAddresses)
                        .Include(w => w.Contact.Addresses)
                        .Include(ep => ep.EmploymentProfile)
                            .ThenInclude(epo => epo.EmploymentPosition)
                            .ThenInclude(or => (or as EmploymentPosition).Organization)
                            //TODO: Update to add stipened employees
                             .Where(l => l.EmploymentProfile.Campus.ToUpper() == "MED SCHOOL" && (l.EmploymentProfile.TotalFTE >= 50 || (l.EmploymentProfile.EmploymentPosition.FirstOrDefault().PayType ?? "").ToUpper() == "STIPEND"))                                                  
                           .Include(w => w.Biographic)
                            .ThenInclude(w => w.LifeEvents)

                        .AsNoTracking()
                        .ToList();

                    mulesoftToParking = DataMap(mulesoftWorkerData);
                    List<WorkerToWUSMParking> list = DataMap(mulesoftWorkerData);

                    foreach (var worker in list)
                    {
                        if (!worker.IsValid(ValidationSeverity.Information))
                        {
                            worker.Status = WorkerToWUSMParkingStatusEnum.ValidationFailed.ToString();
                            worker.Message = "Worker Error: ObjectIdentifier=" + worker.ObjectIdentifier + "Error Messages: " + string.Join(",", worker.Errors.Select(t => t.Message));
                            validationError.AddRange(worker.Errors);
                        }
                        else
                        {
                            mulesoftToParking.Add(worker);
                            worker.Message = $"Validation Successful:{worker.AlternateId}";
                            worker.Status = WorkerToWUSMParkingStatusEnum.Successful.ToString();
                        }
                    }
                    _integrationDatabaseWrapper.InsertWorkerParkingData(list);
                    _logger.LogInformation($"{DRAId}, {CorrelationId}, Task: Completed Processing of worker Records. Inserting {mulesoftWorkerData?.Count} Rows Now");
                }
            }
            else
            {
                responseValue = -1;
                _logger.LogError($"{DRAId}, {CorrelationId}, Error while communicating through Mulesoft worker.");
                throw new Exception($"{DRAId}, {CorrelationId}, Error while communicating through Mulesoft worker.");
            }
            return responseValue;
        }
        public List<WorkerToWUSMParking> DataMap(IList<Worker> workers)
        {
            try
            {
              
                var OWInfo = workers.Select(
                        x =>
                new WorkerToWUSMParking
                {
                    FirstName = x.Name?.FirstName,
                    LastName = x.Name?.LastName,                    
                    MiddleName = x.Name?.MiddleName,
                    Suffix = x.Name?.Suffix,                   
                    LocalId = x.WorkerId,
                    PersonType1 = x.EmploymentProfile != null && x.EmploymentProfile.WorkerPrimaryPositionType != null && x.EmploymentProfile.TerminationDate.ToString() != null
                      ? WorkerStatus(x.EmploymentProfile?.Status.ToString(), x.EmploymentProfile?.RetireeIndicator.ToString(), x.EmploymentProfile.TerminationDate.ToString()) : string.Empty,
                    PersonType2 = x.EmploymentProfile != null && x.EmploymentProfile.WorkerPrimaryPositionType != null 
                   ? WorkerTypeMapping(x.EmploymentProfile.WorkerPrimaryPositionType.ToString()) : string.Empty,
                    AlternateId = x.UniversalId,
                    DriversLicense = string.Empty,
                    Dl_State = string.Empty,                   
                    DOB = x.EmploymentProfile != null && x.EmploymentProfile.HireDate != null ?
                               x.EmploymentProfile.HireDate.Value.ToString("MM/dd/yyyy") : string.Empty,
                    FirstAddress1 = x.Contact?.Addresses?.FirstOrDefault(i => i.PrimaryIndicator == true && i.AddressType?.ToLower() == "home")?.AddressLine1,
                    FirstAddress2 = x.Contact?.Addresses?.FirstOrDefault(i => i.PrimaryIndicator == true && i.AddressType?.ToLower() == "home")?.AddressLine2,
                    FirstCity = x.Contact?.Addresses?.FirstOrDefault(i => i.PrimaryIndicator == true && i.AddressType?.ToLower() == "home")?.City,
                    FirstState = x.Contact?.Addresses?.FirstOrDefault(i => i.PrimaryIndicator == true && i.AddressType?.ToLower() == "home")?.StateProvinceCode,
                    FirstZip = x.Contact?.Addresses?.FirstOrDefault(i => i.PrimaryIndicator == true && i.AddressType?.ToLower() == "home")?.PostalCode,
 

                    MobilePhoneNumber = x.Contact?.PhoneNumbers != null &&
                                  x.Contact.PhoneNumbers.FirstOrDefault(y => y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "mobile") != null ?
                                  (x.Contact?.PhoneNumbers?.FirstOrDefault(y => y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "mobile")?.Number) != null &&
                                  (x.Contact?.PhoneNumbers?.FirstOrDefault(y => y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "mobile")?.Number) != string.Empty ?
                                   string.Format("{0:(###)###-####}", Convert.ToInt64(x.Contact?.PhoneNumbers?.FirstOrDefault(y => y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "mobile")?.Number)) : string.Empty : string.Empty,

                    HomePhoneNumber = x.Contact?.PhoneNumbers != null &&
                                  x.Contact.PhoneNumbers.FirstOrDefault(i => i.PrimaryIndicator == true && i.PhoneType?.ToLower() == "home") != null ?
                                  x.Contact?.PhoneNumbers?.FirstOrDefault(y => y.PhoneType?.ToLower() == "home" && y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "landline")?.Number != null &&
                                  x.Contact?.PhoneNumbers?.FirstOrDefault(y => y.PhoneType?.ToLower() == "home" && y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "landline")?.Number != string.Empty ?
                                  string.Format("{0:(###)###-####}", Convert.ToInt64(x.Contact?.PhoneNumbers?.FirstOrDefault(i => i.PrimaryIndicator == true && i.PhoneType?.ToLower() == "home")?.Number)) : string.Empty : string.Empty,


                    BusinessPhoneNumber = x.Contact?.PhoneNumbers != null &&
                                    x.Contact?.PhoneNumbers?.FirstOrDefault(y => y.PhoneType?.ToLower() == "work" && y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "landline") != null ?
                                    x.Contact?.PhoneNumbers?.FirstOrDefault(y => y.PhoneType?.ToLower() == "work" && y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "landline")?.Number != null &&
                                    x.Contact?.PhoneNumbers?.FirstOrDefault(y => y.PhoneType?.ToLower() == "work" && y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "landline")?.Number != string.Empty ?
                                    string.Format("{0:(###)###-####}", Convert.ToInt64(x.Contact?.PhoneNumbers?.FirstOrDefault(y => y.PhoneType?.ToLower() == "work" && y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "landline")?.Number)) : string.Empty : string.Empty,
                    BusinessExt = string.Empty,
                    UserDefined1 = x.EmploymentProfile != null && x.EmploymentProfile.EmploymentPosition != null
                        ? CheckLength((x.EmploymentProfile?.EmploymentPosition?.FirstOrDefault(y => y.PrimaryJobIndicator == 1)?.Organization?.FirstOrDefault(i => i.OrganizationType?.ToLower() == "supervisory")?.OrganizationCode),50) : string.Empty,

                    UserDefined2 = x.EmploymentProfile != null && x.EmploymentProfile.TerminationDate != null ?
                                    x.EmploymentProfile.TerminationDate.Value.ToString("MM/dd/yyyy") : string.Empty,
                    
                  UserDefined3 = x.EmploymentProfile != null && x.EmploymentProfile.EmploymentPosition != null && x.EmploymentProfile.EmploymentPosition.FirstOrDefault(y => y.PrimaryJobIndicator == 1) != null
                  && x.EmploymentProfile.EmploymentPosition.FirstOrDefault(y => y.PrimaryJobIndicator == 1).PayType != null && x.EmploymentProfile.EmploymentPosition.FirstOrDefault(y => y.PrimaryJobIndicator == 1).PayGroup != null
                  ? EmploymentPositionMapping_New(x.EmploymentProfile.EmploymentPosition.FirstOrDefault(y => y.PrimaryJobIndicator == 1).PayType.ToLower(), x.EmploymentProfile.EmploymentPosition.FirstOrDefault(i => i.PrimaryJobIndicator == 1).PayGroup.ToLower()) : string.Empty,
                    
                   UserDefined4 = x.EmploymentProfile != null
                    ? CheckLength((x.EmploymentProfile?.LocationHierarchy), 50) : string.Empty,
                    UserDefined5 = x.EmploymentProfile != null && x.EmploymentProfile.EmploymentPosition != null
                    ? CheckLength((x.EmploymentProfile?.EmploymentPosition?.FirstOrDefault(i => i.PrimaryJobIndicator == 1)?.BusinessTitle),50) : string.Empty,

                    Email1 = x.Contact?.EmailAddresses?.FirstOrDefault(y => y.PrimaryIndicator == true && y.EmailType?.ToLower() == "work")?.EmailAddress,
                    Email2 = x.Contact?.EmailAddresses?.FirstOrDefault(y => y.PrimaryIndicator == true && y.EmailType?.ToLower() == "home")?.EmailAddress,
                    Email3 = string.Empty,
                    PersonStatus1 = x.EmploymentProfile != null && x.EmploymentProfile.HireDate != null 
                    ? TimeTypeMapping(x.EmploymentProfile?.EmploymentPosition?.FirstOrDefault(y => y.PrimaryJobIndicator == 1)?.TimeType) : string.Empty,
                }
                ).ToList();

                return OWInfo;
            }
            catch (Exception ex)
            {
                var message = ex.ToString();
                List<WorkerToWUSMParking> list = new List<WorkerToWUSMParking>();
                return list;
            }

        }
        public string? WorkerTypeMapping(string? type)
        {
            var typeVal = string.Empty;

            switch (type)
            {
                case "AFFL":
                    typeVal = "O";
                    break;
                case "ASOC":
                typeVal = "L";
                    break;
                case "CRTY":
                    typeVal = "O";
                    break;
                case "SURV":
                    typeVal = "O";
                    break;
                case "UNDR":
                    typeVal = "O";
                    break;
                case "TEMP":
                    typeVal = "O";
                    break;
                case "SCHL":
                    typeVal = "O";
                    break;
                case "FELL":
                    typeVal = "L";
                    break;
                case "GRFL":
                    typeVal = "L";
                    break;
                case "DBPD":
                    typeVal = "G";
                    break;
                case "PRDC":
                    typeVal = "G";
                    break;
                case "RESD":
                    typeVal = "G";
                    break;
                case "UFEL":
                    typeVal = "G";
                    break;
                case "DBGS":
                    typeVal = "G";
                    break;
                case "GFAS":
                    typeVal = "G";
                    break;
                case "GRST":
                    typeVal = "G";
                    break;
                case "GSAS":
                    typeVal = "G";
                    break;
                case "SHRD":
                    typeVal = "G";
                    break;
                case "SHRF":
                    typeVal = "G";
                    break;
                case "EMER":
                    typeVal = "E";
                    break;
                case "EMPF":
                    typeVal = "F";
                    break;
                case "ADJT":
                    typeVal = "F";
                    break;
                case "PFEL":
                    typeVal = "F";
                    break;
                case "STAF":
                    typeVal = "S";
                    break;
                case "CLTR":
                    typeVal = "S";
                    break;
                case "RSAC":
                    typeVal = "S";
                    break;
                case "RFEL":
                    typeVal = "S";
                    break;
                case "CNTG":
                    typeVal = "S";
                    break;
                case "CFAS":
                    typeVal = "S";
                    break;               
                case "FWTR": 
                    typeVal = "S";
                    break;
                case "VSIT":
                    typeVal = "V";
                    break;
                default:
                    typeVal = string.Empty;
                    break;
            }
            return typeVal;
        }
        public string? WorkerStatus(string? status, string? retired, string terminated)
        {
            var typeVal = string.Empty;

            if (retired == "1")
            {
                typeVal = "R";
                status = "Retired";
            }
            else if (terminated.Trim() != null && terminated.Trim() != "") 
            {
                typeVal = "T";
                status = "Terminated";
            }
            //    else
            //{
                switch (status)
                {
                    case "Active":
                        typeVal = "A";
                        break;
                    case "On Leave":
                        typeVal = "L";
                        break;
                    case "Retired":
                        typeVal = "R";
                        break;
                    case "Terminated":
                        typeVal = "T";
                        break;                    
                    default:
                        typeVal = string.Empty;
                        break;
                }
            
            return typeVal;
        }
        public string? TimeTypeMapping(string? type)
        {
            var typeVal = string.Empty;
            switch (type) {
                case "Full_time":
                    typeVal = "FT";
                    break;
                case "Part_time":
                    typeVal = "PT";
                    break;
                default:
                    typeVal = "";
                    break;
            }
            return typeVal;
        }
       

        public string? EmploymentPositionMapping_New(string? paytype, string? paygroup)
        {
            var typeVal = string.Empty;
            if (paytype == "stipend")
            {
                typeVal = "STP";
            }
            else
            {
                switch (paygroup)
                {
                    case "monthly":
                        typeVal = "MON";
                        break;
                    case "biweekly":
                        typeVal = "BW";
                        break;
                    default:
                        typeVal = "";
                        break;
                }
            }

            return typeVal;
        }
        public string? CheckLength(string? value, int length)
        {
            if (value != null)
            {


                return value.Length > length ? value.Substring(0, length) : value;
            }
            else
            {
                return value = string.Empty;
            }
        }
        #endregion
    }
}
