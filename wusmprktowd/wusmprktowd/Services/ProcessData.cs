using wusmprktowd.Models;
using wusmprktowd.Options;
using EA.Email;
using EA.FileIO;
using Microsoft.Extensions.Options;
using EA.Email.Validation;

namespace wusmprktowd.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly IEmailService _emailService;
        private readonly IFileInput<WusmParkingInput> _fileInput;

        private string inputFilePath;
        private string inputFileName;
        List<ValidationError> validationError;
        List<WusmParkingOutput> validWusmParkingList;
        private readonly IFileOutput<WusmParkingOutput> _fileOutput;
        private string _correlationId;

        public ProcessData(ILogger<ProcessData> logger,
                IOptions<DRATaskOptions> dRATaskOptions,
                IOptions<DRAFileIOOptions> draFileIOOptions,
            IEmailService emailService,
            IFileInput<WusmParkingInput> fileInput,
            IFileOutput<WusmParkingOutput> fileOutput       
            )
        {
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;
            _dRAFileIOOptions = draFileIOOptions.Value;
            _emailService = emailService;

            inputFilePath = _dRAFileIOOptions.InputFilepath;
            inputFileName = _dRAFileIOOptions.InputFilename;

            validWusmParkingList = new List<WusmParkingOutput>();
            validationError = new List<ValidationError>();

            _fileInput = fileInput;
            _fileOutput = fileOutput;   
        }

        public int Extract(string CorrelationID)
        {
            try
            {
                _correlationId = CorrelationID;
                ValidateMappedData(validationError, validWusmParkingList, inputFilePath, inputFileName);

                return 1;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        private void ValidateMappedData(List<ValidationError> validationError, List<WusmParkingOutput> validWusmParkingList, string inputFilePath, string InputFileName)
        {
            IList<WusmParkingInput> wusmParkingList = new List<WusmParkingInput>();
            wusmParkingList = _fileInput.TryDeserializeTextFileToCollection(inputFilePath, InputFileName, out IList<string> errorRows, ",", false)?.ToList();

            foreach (string error in errorRows)
            {
                ValidationError err = new ValidationError();
                err.ObjectIdentifier = string.Empty;
                err.Message = error + " Source is a not valid row";
                validationError.Add(err);
            }

            List<WusmParkingOutput> Mappedlist = Mappinglist(wusmParkingList);

            foreach (var parkinglist in Mappedlist)
            {
                if (!parkinglist.IsValid(ValidationSeverity.Information))
                {
                    parkinglist.Status = WUSMParkingStatusEnum.ValidationFailed.ToString();
                    parkinglist.Message = "Worker Error: ObjectIdentifier=" + parkinglist.ObjectIdentifier + "Error Messages: " + string.Join(",", parkinglist.Errors.Select(t => t.Message));
                    validationError.AddRange(parkinglist.Errors);
                }
                else
                {
                    validWusmParkingList.Add(parkinglist);
                }
            }
        }

        private List<WusmParkingOutput> Mappinglist(IList<WusmParkingInput> datalist)
        {

            List<WusmParkingOutput> validlist = new List<WusmParkingOutput>();

            if (datalist == null || datalist?.Count == 0)
            {   //log warning if no records are read in
                _logger.LogWarning($"{_draTaskOptions.TaskID}, {_correlationId}, No records found to process. Exiting gracefully.");
                return validlist;
            }

            validlist.AddRange(datalist.Select(
                x => new WusmParkingOutput
                {
                    Source = "MEDSCHOOL",
                    EmployeeID = x.EmployeeID != null && x.EmployeeID != string.Empty &&
                                Int32.TryParse(x.EmployeeID, out int n) ? x.EmployeeID.PadLeft(6, '0') : string.Empty,

                    PayGroup = x.PayGroup.ToUpper() == "MON" || x.PayGroup.ToUpper() == "BW" || x.PayGroup.ToUpper() == "STP" ? x.PayGroup : string.Empty,

                    DeductionCode = x.DeductionCode,

                    OnGoing = x.OnGoing != null && x.OnGoing != string.Empty &&
                              (x.OnGoing.ToUpper() == "TRUE" || x.OnGoing.ToUpper() == "FALSE") ? x.OnGoing : string.Empty,

                    StartDate = x.StartDate != null && x.StartDate != string.Empty &&
                                Convert.ToDateTime(x.StartDate.ToString()).ToString("yyyy-MM-dd") != "0001-01-01" ?
                                Convert.ToDateTime(x.StartDate.ToString()).ToString("yyyy-MM-dd") : string.Empty,

                    EndDate = x.EndDate != null && x.EndDate != string.Empty &&
                              Convert.ToDateTime(x.EndDate.ToString()).ToString("yyyy-MM-dd") != "0001-01-01" ?
                              Convert.ToDateTime(x.EndDate.ToString()).ToString("yyyy-MM-dd") : string.Empty,

                    DeductionAmount = x.DeductionAmount != null && x.DeductionAmount != string.Empty ?
                                      (Convert.ToString(Math.Round(Convert.ToDecimal(x.DeductionAmount), 2, MidpointRounding.AwayFromZero))) : string.Empty,

                    Frequency = "Monthly",
                    GoalAmount = "0"

                }).ToList());

            return validlist;
        }


        public bool SendWarningEmail(string CorrelationID)
        {
            try
            {
                _emailService.SendMessageAsync(validationError);
                return true;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public int TransformData(string CorrelationID)
        {
            try
            {
                throw new NotImplementedException();
              //  return 1;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public int WriteData(string CorrelationID)
        {
            try
            {
                if (validWusmParkingList.Count > 0)
                {
                    Filesave(validWusmParkingList);
                }

                return 1;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        private void Filesave(List<WusmParkingOutput> validlisttofile)
        {
            SerializeToTextFileOptions fileOptions = new SerializeToTextFileOptions
            {
                IncludeHeader = false,
                AppendToExistingFile = false,
                OverwriteExistingFile = true
            };
            string outPutPath = _dRAFileIOOptions.OutputPath;
            string outputFile = _dRAFileIOOptions.OutputFile;

            _fileOutput.SerializeCollectionToTextFile(validlisttofile, outPutPath, outputFile, fileOptions);
        }
    }
}