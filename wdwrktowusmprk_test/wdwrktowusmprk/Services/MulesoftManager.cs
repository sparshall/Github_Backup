using EA.Email.Validation;
using EA.FileIO.Extensions;
using EA.Mulesoft;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Workers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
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
        private string correlationId;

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

        public string CorrelationId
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

            const int PAGE_SIZE = 100;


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
                            worker.Message = $"Validation Successful:EmployeeID:{worker.EmployeeID}";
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
                    //OW

                    OWRecord = "OW",
                    EmployeeID = x.WorkerId,
                    DriversLicenseExpiredate = x.EmploymentProfile != null && x.EmploymentProfile.TerminationDate != null ?
                                 x.EmploymentProfile.TerminationDate.Value.ToString("MM/dd/yyyy") : string.Empty,
                    LegalLastName = x.Name?.LastName,
                    LegalFirstName = x.Name?.FirstName,
                    MiddleName = x.Name?.MiddleName,
                    SuffixName = x.Name?.Suffix,

                    DOB = x.Biographic != null && x.Biographic.LifeEvents != null && x.Biographic.LifeEvents.BirthDate != null ?
                          x.Biographic.LifeEvents.BirthDate.Value.ToString("MM/dd/yyyy") : string.Empty,
                    PersonType = x.EmploymentProfile != null && x.EmploymentProfile.WorkerPrimaryPositionType != null ? WorkerTypeMapping(x.EmploymentProfile.WorkerPrimaryPositionType) : String.Empty,
                    EmailAddress1 = x.Contact?.EmailAddresses?.FirstOrDefault(y => y.PrimaryIndicator == true && y.EmailType?.ToLower() == "work")?.EmailAddress,

                    BusinessPhone = x.Contact?.PhoneNumbers != null &&
                                    x.Contact?.PhoneNumbers?.FirstOrDefault(y => y.PhoneType?.ToLower() == "work" && y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "landline") != null ?
                                    x.Contact?.PhoneNumbers?.FirstOrDefault(y => y.PhoneType?.ToLower() == "work" && y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "landline")?.Number != null &&
                                    x.Contact?.PhoneNumbers?.FirstOrDefault(y => y.PhoneType?.ToLower() == "work" && y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "landline")?.Number != string.Empty ?
                                    string.Format("{0:(###)###-####}", Convert.ToInt64(x.Contact?.PhoneNumbers?.FirstOrDefault(y => y.PhoneType?.ToLower() == "work" && y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "landline")?.Number)) : string.Empty : string.Empty,

                    MobilePhone = x.Contact?.PhoneNumbers != null &&
                                  x.Contact.PhoneNumbers.FirstOrDefault(y => y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "mobile") != null ?
                                  (x.Contact?.PhoneNumbers?.FirstOrDefault(y => y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "mobile")?.Number) != null &&
                                  (x.Contact?.PhoneNumbers?.FirstOrDefault(y => y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "mobile")?.Number) != string.Empty ?
                                   string.Format("{0:(###)###-####}", Convert.ToInt64(x.Contact?.PhoneNumbers?.FirstOrDefault(y => y.PrimaryIndicator == true && y.DeviceType?.ToLower() == "mobile")?.Number)) : string.Empty : string.Empty,

                    //OA
                    OARecord = "OA",
                    UserDefined1 = x.EmploymentProfile?.EmploymentPosition?.FirstOrDefault(y => y.PrimaryJobIndicator == 1)?.Organization?.FirstOrDefault(i => i.OrganizationType?.ToLower() == "supervisory")?.OrganizationCode,
                    UserDefined2 = x.EmploymentProfile?.CostCenterHierarchyRollup,
                    UserDefined3 = EmploymentPositionMapping(x.EmploymentProfile?.EmploymentPosition?.FirstOrDefault(y => y.PrimaryJobIndicator == 1)),
                    UserDefined4 = x.EmploymentProfile?.LocationHierarchy,
                    UserDefined5 = x.EmploymentProfile?.EmploymentPosition?.FirstOrDefault(i => i.PrimaryJobIndicator == 1)?.BusinessTitle,

                    //AD
                    ADRecord = "AD",
                    Street = x.Contact?.Addresses?.FirstOrDefault(i => i.PrimaryIndicator == true && i.AddressType?.ToLower() == "home")?.AddressLine1,
                    City = x.Contact?.Addresses?.FirstOrDefault(i => i.PrimaryIndicator == true && i.AddressType?.ToLower() == "home")?.City,
                    State = x.Contact?.Addresses?.FirstOrDefault(i => i.PrimaryIndicator == true && i.AddressType?.ToLower() == "home")?.StateProvinceCode,
                    Zip = x.Contact?.Addresses?.FirstOrDefault(i => i.PrimaryIndicator == true && i.AddressType?.ToLower() == "home")?.PostalCode,
                    HomePhone = x.Contact?.PhoneNumbers != null &&
                                  x.Contact.PhoneNumbers.FirstOrDefault(i => i.PrimaryIndicator == true && i.PhoneType?.ToLower() == "home") != null ?
                                  string.Format("{0:(###)###-####}", Convert.ToString(x.Contact?.PhoneNumbers?.FirstOrDefault(i => i.PrimaryIndicator == true && i.PhoneType?.ToLower() == "home")?.PhoneNumberFormatted).Replace(" ", "")) : string.Empty,

                    AddressLine2 = x.Contact?.Addresses?.FirstOrDefault(i => i.PrimaryIndicator == true && i.AddressType?.ToLower() == "home")?.AddressLine2,

                    //AA
                    AARecord = "AA",
                    FingerPrintCode = x.EmploymentProfile?.CampusMailStop.CleanNonASCII(),
                    MiscIDType = x.EmploymentProfile != null && x.EmploymentProfile.TotalFTE != null ?
                                  x.EmploymentProfile.TotalFTE : null,

                    Employer = x.EmploymentProfile?.Status != null ? x.EmploymentProfile?.Status +
                                 (x.EmploymentProfile?.WorkerType != null ? '/' + x.EmploymentProfile?.WorkerType : string.Empty) +
                                 (x.EmploymentProfile?.EmploymentPosition?.FirstOrDefault(i => i.PrimaryJobIndicator == 1) != null ? '/' +
                               x.EmploymentProfile?.EmploymentPosition?.FirstOrDefault(i => i.PrimaryJobIndicator == 1).EmployeeType.ToString() : string.Empty) : string.Empty,

                    Occupation = x.EmploymentProfile?.EmploymentPosition?.FirstOrDefault(i => i.PrimaryJobIndicator == 1)?.TimeType + '/' + "Job FTE:" +
                                 x.EmploymentProfile?.EmploymentPosition?.FirstOrDefault(i => i.PrimaryJobIndicator == 1)?.JobFTE + "%",

                    SchoolName = x.EmploymentProfile?.HireDate != null ? "HireDt:" + Convert.ToDateTime(x.EmploymentProfile?.HireDate.ToString()).ToShortDateString()
                                   + (x.EmploymentProfile?.TerminationDate != null ? "; TermDt:" + Convert.ToDateTime(x.EmploymentProfile?.TerminationDate.ToString()).ToShortDateString() : string.Empty) : string.Empty,
                    SID = x.UniversalId,

                    //OS
                    OSRecord = "OS",
                    Code = "DOH",
                    Description = x.EmploymentProfile != null && x.EmploymentProfile.HireDate != null ? Convert.ToDateTime(x.EmploymentProfile?.HireDate.ToString()).ToShortDateString() : string.Empty,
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
        public string WorkerTypeMapping(string type)
        {
            var typeVal = string.Empty;

            switch (type)
            {
                case "AFFL":
                case "CRTY":
                case "SURV":
                case "UNDR":
                case "TEMP":
                case "SCHL":
                    typeVal = "O";
                    break;
                //case "ASOC": //Moved to the code block for "S" PersonType 
                //case "FWTR": //Moved to the code block for "S" PersonType 
                case "FELL":
                case "GRFL":
                    typeVal = "L";
                    break;
                case "DBPD":
                case "PRDC":
                case "RESD":
                case "UFEL":
                case "DBGS":
                case "GFAS":
                case "GRST":
                case "GSAS":
                case "SHRD":
                case "SHRF":
                    typeVal = "G";
                    break;
                case "EMER":
                    typeVal = "E";
                    break;
                case "EMPF":
                case "ADJT":
                case "PFEL":
                    typeVal = "F";
                    break;
                case "STAF":
                case "CLTR":
                case "RSAC":
                case "RFEL":
                case "CNTG":
                case "CFAS":
                case "ASOC": //Moved from the "L" PersonType code block 
                case "FWTR": //Moved from the "L" PersonType code block 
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

        public string EmploymentPositionMapping(EmploymentPosition employmentPosition)
        {
            var typeVal = string.Empty;
            if (employmentPosition?.PayType == "Stipend")
            {
                typeVal = "STP";
            }
            else
            {
                switch (employmentPosition?.PayGroup)
                {
                    case "Monthly":
                        typeVal = "MON";
                        break;
                    case "Biweekly":
                        typeVal = "BW";
                        break;
                    default:
                        typeVal = "";
                        break;
                }
            }

            return typeVal;
        }

        #endregion
    }
}
