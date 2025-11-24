using System;
using System.Threading;
using System.Threading.Tasks;
using wdjrnltopmw.Options;
using EA.TaskRunner;
using Microsoft.Extensions.Logging;
using wdjrnltopmw.Models;
using EA.FileIO;
using EA.Email;
using EA.Email.Validation;
using System.Collections.Generic;
using System.Linq;
using wdjrnltopmw.Data;

namespace wdjrnltopmw
{
    public class DRA1 : IRunnable
    {
        private readonly ILogger<DRA1> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly IFileInput<JournalToInput> _fileInput;
        private readonly IEmailService _emailService;
        private readonly IPMWebManager _pmwebmanager;
        private readonly LookupContext _lookupContext;
        private readonly IIntegrationDatabaseWrapper _integrationDatabaseWrapper;
        private readonly IntDBContext _dbContext;
        private IEnumerable<JournalSpendCategory> _journalCategory;
        private JournalWID2RecordNumber _journalWID2RecordNumber;
        private ICustomEmailObjects<CustomEmail> _emailMessages;
        private IEmailActions _emailActionService;

        public DRA1(ILogger<DRA1> logger, 
            DRATaskOptions draTaskOptions, 
            DRAFileIOOptions draFileIOOptions,
            IFileInput<JournalToInput> fileInput,
            IEmailService  emailService,
            IPMWebManager pmwebmanager,
            LookupContext lookupContext,
            IIntegrationDatabaseWrapper integrationDatabaseWrapper,
            IntDBContext dbContext,
            ICustomEmailObjects<CustomEmail> emailMessages,
            IEmailActions emailActions
            )
        {
            // If you need to use the EA.FILEIO nuget package - It will need to be added. We have the options here as a help.
            _draTaskOptions = draTaskOptions;
            _dRAFileIOOptions = draFileIOOptions;
            _emailService = emailService;
            _fileInput = fileInput;
            _logger = logger;
            _pmwebmanager = pmwebmanager;
            _lookupContext = lookupContext;
            _integrationDatabaseWrapper = integrationDatabaseWrapper;
            _dbContext = dbContext;
            _emailMessages = emailMessages;
            _emailActionService = emailActions;
        }

        public Task RunAsync(ITask currentTask, CancellationToken cancellationToken)
        {
            var correlationId = currentTask.TaskStatus.LastRunId;

            if (string.IsNullOrEmpty(correlationId))
            {
                return Task.FromException(new ArgumentNullException(nameof(correlationId), "Correlation ID is required."));
            }
            var DRAId = _draTaskOptions.TaskID;
            string LogMessageFormatter(string message) => $"{DRAId}, {correlationId}, {message}";
            _pmwebmanager.CorrelationId = correlationId;

            try
            {
                _logger.LogInformation($"{DRAId}, {correlationId}, Task: Begin work");

                #region [ ============= DRA Journal data Truncate before run Logic ===========]
                _integrationDatabaseWrapper.TruncateJournalPMWebRecords();
                #endregion

                #region [========================= Read Flat File to List =====================]

                List<ValidationError> validationError = new List<ValidationError>();
                FormattedErrors formatedErrors = new FormattedErrors();
                List<InputToPMWebJournal> validjournalList = new List<InputToPMWebJournal>();
                List<CustomEmail> listEmailMessages = new List<CustomEmail>();

                var inputFilePath = _dRAFileIOOptions.InputFilepath;
                var inputFileName = _dRAFileIOOptions.InputFileName;

                IList<JournalToInput> journalList = new List<JournalToInput>();

                journalList = _fileInput.TryDeserializeTextFileToCollection(inputFilePath, inputFileName, out IList<string> errorRows, "|", false)?.ToList();

                if (errorRows.Count > 0) 
                {
                    foreach (string error in errorRows)
                    {
                        listEmailMessages.Add(new CustomEmail() { Message = error, Action="Validate File Format and Rerun File" });
                    }

                    _emailMessages.SendCustomListAsync(listEmailMessages, subject:"Error:  File Format Invalid. wdjrnltopmw").GetAwaiter().GetResult();
                    _logger.LogError($"{DRAId}, {correlationId}, Task: Invalid File Format");
                    return Task.FromException(new Exception("Invalid File Format"));
                }


                #endregion

                if (journalList[0]!=null) // Do not perform work if there are no records
                {
                    _logger.LogInformation($"{DRAId}, {correlationId}, Task: {journalList.Count} records found in input file");


                    #region [============ Read SpendCategory table from DRA_LookUp_DB ============ ]

                        IEnumerable<JournalSpendCategory> journalSpendCategories = LoadjournalCategory();

                    #endregion

                    #region [================ Validate valid data and invalid data ================]
                    List<InputToPMWebJournal> Mappedlist = Mappinglist(journalList);


                    ValidateData(listEmailMessages, formatedErrors, validationError, validjournalList, Mappedlist, journalSpendCategories.ToList(), currentTask);
                    foreach (string error in errorRows)
                    {
                        ValidationError err = new ValidationError();
                        err.ObjectIdentifier = string.Empty;
                        err.Message = error;
                        validationError.Add(err);
                        listEmailMessages.Add(new CustomEmail() { Message = error });
                    }
                    #endregion

                    #region [================== Check Service Alive from PMWeb ====================]

                    var isServiceAlive = _pmwebmanager.CheckJournalEntriesServiceAlive();

                    if (isServiceAlive)
                    {
                        for (int i = 0; i < Mappedlist.Count; i++)
                        {
                            #region [ ======== PMWeb Journal Data Logic =========]
                            if (Mappedlist[i].Status != JournalToPMWebStatusEnum.ValidationFailed.ToString())
                                _pmwebmanager.ProcessJournalAsync(Mappedlist[i], validationError, formatedErrors).GetAwaiter().GetResult();
                            #endregion
                        }
                    }
                    else
                    {
                        _logger.LogError($"{DRAId}, {correlationId}, Task: Unable to reach Journal Service");
                        return Task.FromException(new Exception("Unable to reach Journal Service"));
                    }
                    #endregion

                    #region [============= Valid records Insert to Integration database ==========]

                    _integrationDatabaseWrapper.InsertJournalData(Mappedlist);
                    _logger.LogInformation($"{ DRAId}, { correlationId}, Task: Completed Processing of PMWeb Journal Records. Inserting {validjournalList.Count} Rows Now");

                    #endregion

                    #region [==================== Sent Invalid data to email =====================]

                    if (validationError.Count > 0)
                    {
                        //_emailService.SendMessageAsync(validationError).GetAwaiter().GetResult();

                        listEmailMessages = AddMessagesFromFormated(listEmailMessages, formatedErrors);

                        _emailMessages.SendCustomListAsync(listEmailMessages).GetAwaiter().GetResult();
                        _logger.LogWarning(LogMessageFormatter($"{DRAId}, {correlationId},Task: Finished Processing, Overall Results WARNING: There are {validationError.Count} rows that failed to process"));
                        throw new DRAWarningException(new List<string> { $"Finished Processing, Overall Results WARNING: There are {validationError.Count} rows that failed to process" });
                    }
                    #endregion

                    cancellationToken.ThrowIfCancellationRequested();
                }
                else
                    _logger.LogInformation($"{DRAId}, {correlationId}, Task: No records found in input file");
                
                _logger.LogInformation($"{DRAId}, {correlationId}, Task: End work");
            }
            catch (TaskCanceledException)
            {
                _logger.LogError($"{DRAId}, {correlationId}, Task: Cancelled");

                return Task.FromCanceled(cancellationToken);
            }
            catch (Exception e)
            {
                _logger.LogError($"{DRAId}, {correlationId}, Task: Failed Work");

                var es = e?.ToString();
                var ein = e?.InnerException?.ToString() ?? "";

                if (es == null) es = "";

                var errorMessage = "Exception: " + es + "InnerException: " + ein;

                _logger.LogError($"{DRAId}, {correlationId}, {errorMessage}, {es}, {ein}");
                _logger.LogError($"{DRAId}, {correlationId}, Task: Exit task");

                return Task.FromException(e);
            }
            finally
            {
                // ======= Save Last Runs for All Endpoints =======
                _dbContext.SaveChangesAsync(cancellationToken)
                    .GetAwaiter()
                    .GetResult();
            }
            return Task.CompletedTask;
        }

        private List<CustomEmail> AddMessagesFromFormated(List<CustomEmail> messages, FormattedErrors formatted) 
        {
            List<CustomEmail> messageList = new List<CustomEmail>();
            messageList.AddRange(messages);

            foreach (var item in formatted.GetFormatedErrors)
            {
                messageList.Add(new CustomEmail() { ID = item.ID, Identifier = item.IdType, Message = item.ErrorMessage, Source= item.Source, OperationalTransaction=item.OperationalTransaction, Action= _emailActionService.GetAction(item.ErrorMessage)});
            }
            return messageList;
        }

        private IEnumerable<JournalSpendCategory> LoadjournalCategory()
        {
            _journalCategory = _lookupContext.JournalSpendCategory.ToList();
            if (!_journalCategory.Any())
            {
                throw new Exception("FAILED. Unable to retieve any Journal Spend Category list from lookup context.");
            }
            return _journalCategory;
        }

        private void ValidateData(List<CustomEmail> emailMessages, FormattedErrors formatedErrors, List<ValidationError> validationError, List<InputToPMWebJournal> validjournalList, IList<InputToPMWebJournal> Mappedlist, IEnumerable<JournalSpendCategory> journalSpendCategories, ITask currentTask)
        {            
            var DRAId = _draTaskOptions.TaskID; 
            var correlationId = currentTask.TaskStatus.LastRunId;
            var crossRefRecordPrefix = _dRAFileIOOptions.JournalRecordNumberPrefix;

            var validSpendlist = journalSpendCategories.Where(c => c.isValidMapping == "1").ToList();
            var invalidSpendList= journalSpendCategories.Where(c => c.isValidMapping == "0" || c.isValidMapping == string.Empty).ToList();
            foreach (var journaldatalist in Mappedlist)
            {
                //5/4/2022 Adding handling Journal Line WID> is more than 30 characters wideDRA: INT356 - PMWeb Journal ID Truncation Issue
                // Do it only for valid journal records
                if (string.IsNullOrEmpty(journaldatalist.CostCode) && !string.IsNullOrEmpty(journaldatalist.RevenueCode))
                {
                    journaldatalist.CostCode = "SC368";
                }

                if (string.IsNullOrEmpty(journaldatalist.Description) && !string.IsNullOrEmpty(journaldatalist.JournalSource))
                {
                    journaldatalist.Description = journaldatalist.JournalSource;
                }

                if (!journaldatalist.IsValid(ValidationSeverity.Information))
                {
                    //this is where isvalid is checked.  any additional information is accessed like below.
                    //do we want custom message format?
                    journaldatalist.Status = JournalToPMWebStatusEnum.ValidationFailed.ToString();
                    journaldatalist.Message = "Journal Error: ObjectIdentifier=" + journaldatalist.ObjectIdentifier + "Error Messages: " + string.Join(",", journaldatalist.Errors.Select(t => t.Message));
                    //emailMessages.Add(new CustomEmail() { Identifier = journaldatalist.ObjectIdentifier, IdentifierID = journaldatalist.Id.ToString(), Message = string.Join(",", journaldatalist.Errors.Select(t => t.Message))});
                    validationError.AddRange(journaldatalist.Errors);
                    formatedErrors.AddError(journaldatalist.JournalLineWID , "JournalLineWID", string.Join(",", journaldatalist.Errors.Select(t => t.Message)),"WD Journal File", journaldatalist.OperationalTransaction);
                    //add error object mapping
                }
                else
                {
                    if (validSpendlist.Where(x => x.SpendCategory.ToLower() == journaldatalist.CostCode.ToLower()).ToList().Count > 0)
                    {
                        //Check lenght of JournalLineWID for INT356 - Do it only for valid journal records
                        // Truncate Description field to max (500 chars) allowed by PMWeb data definition length. https://jira.wustl.edu/browse/EA-12287
                        if(journaldatalist.Description.Length>500)
                        { 
                            journaldatalist.Description = journaldatalist.Description.Truncate(500); 
                        }

                        var journalLineWID = journaldatalist.JournalLineWID;
                        if (journalLineWID.Length>30) // https://jira.wustl.edu/browse/EA-11777
                        {                            
                            // JournalNumber is where new generated number is stored. journalLineWID is for original number
                            _journalWID2RecordNumber = _lookupContext.JournalWID2RecordNumber.FirstOrDefault(c => c.JournalLineWID == journalLineWID);
                                                        
                            if (_journalWID2RecordNumber != null)
                            {  // assign JournalLineWID  value of JournalRecordNumber
                                journaldatalist.JournalLineWID = _journalWID2RecordNumber.JournalNumber.ToString();
                            }
                            else
                            {  // not in cross-ref table, check PMWeb to see if there is a matching by first 30 chars of JournalLineWID record                                
                                var journalLineWID30CharsOnly = journalLineWID.Substring(0, 30);
                                journaldatalist.JournalLineWID = journalLineWID30CharsOnly;
                                var pmwebJournal = _pmwebmanager.GetJournal(journaldatalist); // look up existing in PMWeb journal record with 30 chars LineId
                                // If match found, just use that shorten to 30 chars number without using cross-ref table nunmbers
                                if(pmwebJournal==null)
                                {   //no match in PMWeb, create entry in cross-ref table so new record can be added to PMWeb with line generated number
                                    var journalWID2RecordNumber = new JournalWID2RecordNumber();
                                    journalWID2RecordNumber.JournalLineWID = journalLineWID; // save original journal Line Id
                                    
                                    journalWID2RecordNumber.JournalNumber = String.Empty; // Can't be Null but actiual value will be generated in the next step.
                                    _lookupContext.JournalWID2RecordNumber.Add(journalWID2RecordNumber);
                                    _lookupContext.SaveChanges();
                                    
                                    // create new JournalLineWID for PMWeb to keep it under 30 chars using autogenerated record number in cross-ref table JournalWID2RecordNumber
                                    journaldatalist.JournalLineWID = crossRefRecordPrefix + journalWID2RecordNumber.JournalRecordNumber.ToString();
                                    var _journalWID2RecordNumberInserted = _lookupContext.JournalWID2RecordNumber.First(i => i.JournalRecordNumber == journalWID2RecordNumber.JournalRecordNumber);
                                    
                                    _journalWID2RecordNumberInserted.JournalNumber = journaldatalist.JournalLineWID;
                                    _lookupContext.SaveChanges();
                                }                               
                                
                            }
                        
                        }
                        var costcode = validSpendlist.Where(x => x.SpendCategory.ToLower() == journaldatalist.CostCode.ToLower()).FirstOrDefault();
                        journaldatalist.CostCode = costcode.CostCode;
                        validjournalList.Add(journaldatalist);
                    }
                    else
                    {
                        journaldatalist.Message = "Journal Error: ObjectIdentifier=" + journaldatalist.ObjectIdentifier + " Error Messages: Cost code does not match with SpendCategory";
                        journaldatalist.Status = JournalToPMWebStatusEnum.ValidationFailed.ToString();
                        ValidationError erro = new ValidationError();
                        _logger.LogError($"{DRAId},{correlationId}, Error Messages: Cost code does not match with SpendCategory");
                        erro.Message = "Journal Error: ObjectIdentifier=" + journaldatalist.ObjectIdentifier + " Error Messages: Cost code does not match with SpendCategory";
                        erro.ClassName = nameof(InputToPMWebJournal);
                        erro.ObjectIdentifier = $"JournalNumber : {journaldatalist.JournalNumber}, JournalLineWID : {journaldatalist.JournalLineWID}";
                        //emailMessages.Add(new CustomEmail() {  ID=journaldatalist.JournalNumber + ":" + journaldatalist.JournalLineWID, Identifier="Journal ID and JournalLineWID", Message=journaldatalist.Message, CallingClass="DRA1" });
                        validationError.Add(erro);
                        formatedErrors.AddError(journaldatalist.JournalLineWID, "JournalLineWID", "Required data element Spend (or Revenue) Category was not provided by Workday.", "WD Journal File", journaldatalist.OperationalTransaction);
                        //add error object mapping
                    }
                }
            }
        }

        private List<InputToPMWebJournal> Mappinglist(IList<JournalToInput> datalist)
        {
            List<InputToPMWebJournal> validlist = new List<InputToPMWebJournal>();

            validlist.AddRange(datalist.Select(
                x => new InputToPMWebJournal
                {
                    JournalNumber = x.JournalNumber,
                    JournalLineWID = x.JournalLineWID,
                    ProjectNumber = x.ProjectNumber,
                    Description = x.Description,
                    AccountingDate = x.AccountingDate,
                    Amount = x.Amount,
                    HardCoded1 = "Original Commitments",
                    HardCoded2 = "Actual Costs - Commitment",
                    CalculatedUsingAccountingDate = !string.IsNullOrWhiteSpace(x.AccountingDate)? "FY" + GetFinancialYear(Convert.ToDateTime(x.AccountingDate)).ToString().Substring(2,2) + " " + Convert.ToDateTime(x.AccountingDate).ToString("MMMM").Substring(0, 3): string.Empty,
                    CostCode = x.CostCode,
                    JournalSource = x.JournalSource,
                    RevenueCode = x.RevenueCode,
                    OperationalTransaction = x.OperationalTransaction

                }).ToList()); 

            return validlist;
        }

        #region  [============= Calcuate Fiscal Year ===============]

        public static int GetFinancialYear(DateTime currentDate)
        {
            int FinYear;
            if (currentDate.Month < 7)
                FinYear = currentDate.Year;
            else
                FinYear = currentDate.Year + 1;
            return FinYear;
        }
        #endregion
    }
}

