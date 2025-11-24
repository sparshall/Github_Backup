using System;
using System.Threading;
using System.Threading.Tasks;
using sisstutot2flexdan.Data;
using sisstutot2flexdan.Options;
using EA.TaskRunner;
using Microsoft.Extensions.Logging;
using EA.Mulesoft.Models;
using EA.Mulesoft.Providers;
using EA.FileIO;
using sisstutot2flexdan.Models.T2;
using EA.Email;
using EA.Mulesoft.Models.Domain;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using sisstutot2flexdan.Models.T2.Constants;
using sisstutot2flexdan.Models;
using EA.Mulesoft.Wrappers;
using sisstutot2flexdan.Extensions;
using sisstutot2flexdan.Models.Error;

namespace sisstutot2flexdan
{
    public class DRA1 : IRunnable
    {
        private readonly ILogger<DRA1> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly IFileOutput<T2FlexFileFormat> _fileOutput;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly IntDBContext _intDbContext;
        private readonly SISDBContext _sisDBContext;
        private readonly IMulesoftManager _mulesoftManager;
        private readonly IStudentProvider _studentProvider;
        private readonly T2FlexDefaultOptions _t2FlexDefaultOptions;
        private readonly IT2FlexMapper _t2FlexMapper;
        private readonly IEmailService _emailService;
        private readonly ICustomEmailObjects<EmailMessageListItem> _customEmailObjects;
        private readonly ITransformManager _transformManager;
        private string _correlationId;
        private string _DRAID;
        private int _countOfStudents;

        public DRA1(ILogger<DRA1> logger, DRATaskOptions draTaskOptions, IFileOutput<T2FlexFileFormat> fileOutput, DRAFileIOOptions draFileIOOptions, IntDBContext integrationDbContext, SISDBContext sisDBContext, IMulesoftManager mulesoftManager, IStudentProvider studentProvider, T2FlexDefaultOptions t2FlexDefaultOptions, IT2FlexMapper t2FlexMapper, IEmailService emailService, ITransformManager transformManager, ICustomEmailObjects<EmailMessageListItem> customEmailObjects)
        {
            _logger = logger;
            _draTaskOptions = draTaskOptions;
            _fileOutput = fileOutput;            
            _dRAFileIOOptions = draFileIOOptions;
            _intDbContext = integrationDbContext;
            _sisDBContext = sisDBContext;
            _mulesoftManager = mulesoftManager;
            _studentProvider = studentProvider;            
            _t2FlexDefaultOptions = t2FlexDefaultOptions;
            _t2FlexMapper = t2FlexMapper;
            _emailService = emailService;
            _customEmailObjects = customEmailObjects;
            _transformManager = transformManager;
        }

        public Task RunAsync(ITask currentTask, CancellationToken cancellationToken)
        {
            _correlationId = currentTask.TaskStatus?.LastRunId;
            if (string.IsNullOrEmpty(_correlationId))
            {
                return Task.FromException(new ArgumentNullException(nameof(_correlationId), "Correlation ID is required."));
            }
            var x = _t2FlexDefaultOptions;
            _DRAID = _draTaskOptions.TaskID;
            var startupDateTime = DateTime.UtcNow;

            try
            {                
                _logger.LogInformation($"{_DRAID}, {_correlationId}, Task: Begin work");
                var lastRunDate = _intDbContext.GetLastRunDateTime(nameof(sisstutot2flexdan));
                _mulesoftManager.CorrelationId = _correlationId;

                T2FlexMappingAndDataCleanup(_DRAID, _correlationId);

                #region Get Student Data From Mulesoft
                var studentRequestOptions = _mulesoftManager.BuildStudentRequestOptions(_correlationId);
                _logger.LogInformation($"{_DRAID}, {_correlationId}, Begin Call GetAllStudents");

                var studentCount = _mulesoftManager.GetAllStudents(studentRequestOptions);

                if (studentCount <= 0)
                {
                    _logger.LogInformation($"{_DRAID}, {_correlationId}, {studentCount} students found");
                    throw new Exception($"An error was received from the Mulesoft provider that indicates an unknown failure or no records were found to process.");
                }
                #endregion

                #region Get Student Data From SIS                
                _logger.LogInformation($"{_DRAID}, {_correlationId}, Retrieving SISDB Data");
                var sisStudentRequest = _sisDBContext.GetStudentsFromSIS();                
                var mapped = mapSISBaseData(sisStudentRequest);
                _intDbContext.SISFlexData.AddRange(mapped);
                _intDbContext.SaveChanges();
                _logger.LogInformation($"{_DRAID}, {_correlationId}, Save of SIS Data to Database Complete");

                if (mapped.Count <= 0)
                {
                    _logger.LogInformation($"{_DRAID}, {_correlationId}, {mapped.Count} students found");
                    throw new Exception($"An error was received from the SISDB provider that indicates an unknown failure or no records were found to process.");
                }                
                #endregion

                #region Merge Mulesoft and Student Data                
                ProcessMuleStudents();
                ProcessHomeMuleStudents();
                MergeSISStudentData();
                #endregion

                #region Process Merged Student Data                
                ProcessStudents(_countOfStudents, _DRAID, _correlationId);
                _logger.LogInformation($"{_DRAID}, {_correlationId}, Retrieving valid data for file output");
                var forOutput = _intDbContext.FlexMappings.Where(t => t.ValidRow).AsEnumerable<T2FlexFileFormat>().ToList();
                #endregion

                #region Write to File and Send Validation Email Failures
                _logger.LogInformation($"{_DRAID}, {_correlationId}, Writing {forOutput?.Count} records to file");
                var fileOptions = new SerializeToTextFileOptions { OverwriteExistingFile = true, AppendToExistingFile = false };
                _fileOutput.SerializeCollectionToTextFile(forOutput, _dRAFileIOOptions.OutputPath, _dRAFileIOOptions.OutputFile, fileOptions);
                cancellationToken.ThrowIfCancellationRequested();                
                _logger.LogInformation($"{_DRAID}, {_correlationId}, Task: Post Run Cleanup");
                _intDbContext.AddLastRunDate(_correlationId, nameof(sisstutot2flexdan), startupDateTime);
                _intDbContext.SaveChanges();
                var invalid = _intDbContext.FlexMappings.Where(t => !t.ValidRow).ToList();
                if (invalid.Count > 0)
                {
                    SendValidationErrors(_DRAID, _correlationId, invalid);
                    throw new DRAWarningException(new List<string> { nameof(sisstutot2flexdan), $"{invalid.Count} Validation failures" });
                }
                #endregion

                _logger.LogInformation($"{_DRAID}, {_correlationId}, Task: End work");
            }
            catch (TaskCanceledException)
            {
                _logger.LogWarning($"{_DRAID}, {_correlationId}, Task: Canceled");

                return Task.FromCanceled(cancellationToken);
            }
            catch (Exception e)
            {
                var outerMessage = e?.Message ?? string.Empty;
                var innerMessage = e?.InnerException?.Message ?? string.Empty;

                var errorMessage = $"Task: Failed Work, Exception: {outerMessage}, InnerException: {innerMessage}";

                _logger.LogError($"{_DRAID}, {_correlationId}, {errorMessage}");

                return Task.FromException(e);
            }
            return Task.CompletedTask;
        }

        #region mapSISBaseData
        private IList<T2FlexSISMapping> mapSISBaseData(List<SISBaseData> sisStudentRequest)
        {
            var list = new List<T2FlexSISMapping>();
            foreach(var x in sisStudentRequest)
                list.Add(new T2FlexSISMapping { complexName = x.complexName, grad_undergrad = x.grad_undergrad, isFreshman = x.isFreshman, isLoftsHousing = x.isLoftsHousing, isWashuHousing = x.isWashuHousing, sisId = x.sisId, year_code = x.year_code });
            return list;
        }
        #endregion
                
        #region ProcessMuleStudents
        public bool ProcessMuleStudents()
        {
            int take = _draTaskOptions?.DefaultPageSize > 0 ? _draTaskOptions.DefaultPageSize : 500;
            try
            {
                _logger.LogInformation($"{_DRAID}, {_correlationId}, Begin Processing MuleSoft Students");
                var studentList = _intDbContext.MuleStudentMergedData.AsNoTracking().Select(t => t.TertiaryID).Distinct().ToList();

                int studentCount = _intDbContext.Students.AsNoTracking().Count();
                _logger.LogInformation($"{_DRAID}, {_correlationId}, Retrieved {studentCount} Students");
                var options = _intDbContext._options;
                if (studentCount == 0)
                    return false;
                int loopCount = studentCount % take == 0 ? studentCount / take : (studentCount / take) + 1;
                for (int n = 0; n < loopCount; n++)
                {
                    var fromMulesoft = RetrieveStudents(n * take, take);
                    var ids = fromMulesoft.Select(t => t.StudentId).ToList();
                    var toProcess = ids.ToList();
                    var readyToAdd = CreateSISStudentFromMulesoft(fromMulesoft.Where(t => toProcess.Contains(t.StudentId)).ToList());

                    using var context = new IntDBContext(options);
                    foreach (var m in readyToAdd)
                    {
                        context.MuleStudentMergedData.Add(m);
                    }
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($" DRAId: {_DRAID}, Correlation Id: {_correlationId}, Exception:  {ex}");
            }
            return true;        }
        #endregion

        #region ProcessHomeMuleStudents
        public bool ProcessHomeMuleStudents()
        {
            int take = _draTaskOptions?.DefaultPageSize > 0 ? _draTaskOptions.DefaultPageSize : 500;
            try
            {
                _logger.LogInformation($"{_DRAID}, {_correlationId}, Begin Processing MuleSoft Students");
                var studentList = _intDbContext.MuleStudentMergedData.AsNoTracking().Select(t => t.TertiaryID).Distinct().ToList();

                int studentCount = _intDbContext.Students.AsNoTracking().Count();
                _logger.LogInformation($"{_DRAID}, {_correlationId}, Retrieved {studentCount} Students");
                var options = _intDbContext._options;
                if (studentCount == 0)
                    return false;
                int loopCount = studentCount % take == 0 ? studentCount / take : (studentCount / take) + 1;
                for (int n = 0; n < loopCount; n++)
                {
                    var fromMulesoft = RetrieveStudents(n * take, take);
                    var ids = fromMulesoft.Select(t => t.StudentId).ToList();
                    var toProcess = ids.ToList();
                    var readyToAdd = CreateHomeSISStudentFromMulesoft(fromMulesoft.Where(t => toProcess.Contains(t.StudentId)).ToList());

                    using var context = new IntDBContext(options);
                    foreach (var m in readyToAdd)
                    {
                        context.MuleStudentMergedData.Add(m);
                    }
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($" DRAId: {_DRAID}, Correlation Id: {_correlationId}, Exception:  {ex}");
            }
            return true;
        }
        #endregion

        #region CreateSISStudentFromMulesoft
        public List<MuleStudentMergedData> CreateSISStudentFromMulesoft(List<Student> students)
        {
            _logger.LogInformation($"{_DRAID}, {_correlationId}, Creating Students Local Address from Mulesoft");
            var unvalidatedList = new List<MuleStudentMergedData>();
            foreach (var student in students)
            {
                var unvalidated = _transformManager.CreateStudentFromMuleSoftStudent(student);
                unvalidatedList.Add(unvalidated);
            }
            _logger.LogInformation($"{_DRAID}, {_correlationId}, Finished Creating Students Local Address from Mulesoft");
            return unvalidatedList;
        }
        #endregion

        #region CreateHomeSISStudentFromMulesoft
        public List<MuleStudentMergedData> CreateHomeSISStudentFromMulesoft(List<Student> students)
        {
            _logger.LogInformation($"{_DRAID}, {_correlationId}, Creating Students Home Address from Mulesoft");
            var unvalidatedList = new List<MuleStudentMergedData>();
            foreach (var student in students)
            {
                var unvalidated = _transformManager.CreateHomeStudentFromMuleSoftStudent(student);
                unvalidatedList.Add(unvalidated);
            }
            _logger.LogInformation($"{_DRAID}, {_correlationId}, Finished Creating Students Home Address from Mulesoft");
            return unvalidatedList;
        }
        #endregion

        #region MergeSISStudentData
        private void MergeSISStudentData()
        {
            _logger.LogInformation($"{_DRAID}, {_correlationId}, Creating Updates for MergeSISStudentData");
            var sisStudentsData = _intDbContext.SISFlexData.AsNoTracking().Select(t => t.sisId.ToString()).ToList();
            var mulesoftStudentData = _intDbContext.MuleStudentMergedData.Select(t => t.TertiaryID).ToList();
            var updates = mulesoftStudentData.Intersect(sisStudentsData).ToList();

            ProcessUpdates(updates);
        }
        #endregion

        #region ProcessUpdates        
        private void ProcessUpdates(List<string> updates)
        {
            _logger.LogInformation($"{_draTaskOptions.TaskID}, {_correlationId}, Creating items to update");
            var updateItems = (from t in _intDbContext.SISFlexData.OrderBy(t => t.sisId)
                               join z in _intDbContext.MuleStudentMergedData.DefaultIfEmpty() on t.sisId.ToString() equals z.TertiaryID
                               where updates.Contains(t.sisId.ToString())
                               select z.CreateStudentFromSISandMuleMergedData(z, t)).ToList();
            _countOfStudents = updateItems.Count();
            using var context = new IntDBContext(_intDbContext._options);
            context.Set<MuleStudentMergedData>().UpdateRange(updateItems);
            context.SaveChanges();
            _logger.LogInformation($"{_DRAID}, {_correlationId}, Finished Saving Updates");
        }
        #endregion

        #region ProcessStudents
        public void ProcessStudents(int _countOfStudents, string _DRAID, string correlationId)
        {
            try
            {
                var pages = _countOfStudents % _t2FlexDefaultOptions.PAGE_SIZE == 0 ? _countOfStudents / _t2FlexDefaultOptions.PAGE_SIZE : (_countOfStudents / _t2FlexDefaultOptions.PAGE_SIZE) + 1;
                _logger.LogInformation($"{_DRAID}, {correlationId}, Preparing to process {_countOfStudents} students");
                var totalStudentsProcessed = 0;
                var homeAddressProcessed = 0;
                var studentAddressProcessed = 0;

                for (int n = 0; n < pages; n++)
                {
                    _logger.LogInformation($"{_DRAID}, {correlationId}, Retrieving page {n + 1} of {pages}, PageSize={_t2FlexDefaultOptions.PAGE_SIZE}");
                    var students = RetriveMergedStudents(n * _t2FlexDefaultOptions.PAGE_SIZE, _t2FlexDefaultOptions.PAGE_SIZE);
                    var toSave = new List<T2FlexMapping>();

                    foreach (var student in students)
                    {
                        _logger.LogDebug($"{_DRAID}, {correlationId}, Processing Record StudentId={student?.TertiaryID}, Name={student?.FirstName} {student?.LastName}");
                        var mapped = _t2FlexMapper.MapMergedStudentToT2Flex(student);
                        _logger.LogDebug($"{_DRAID}, {correlationId}, Mapped Record for StudentId={student?.TertiaryID}, Name={student?.FirstName} {student?.LastName}");
                        if (mapped != null)
                        {
                            _t2FlexMapper.Validate(mapped);
                            toSave.Add(mapped);
                            studentAddressProcessed++;
                        }
                        totalStudentsProcessed++;
                    };

                    _logger.LogInformation($"{_DRAID}, {correlationId}, Saving to database {toSave.Count()} records, Total Students Processed={totalStudentsProcessed}, Total Student Records={studentAddressProcessed}, Total Home Records={homeAddressProcessed}");
                    _intDbContext.FlexMappings.AddRange(toSave);
                    _intDbContext.SaveChanges();
                    _logger.LogInformation($"{_DRAID}, {correlationId}, Save to Database Complete");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_DRAID}, {correlationId}, An error occurred processing students {ex.Message}, {ex.StackTrace}");
                throw;
            }
        }
        #endregion

        #region RetrieveStudents
        public IList<Student> RetrieveStudents(int skip = 0, int take = 500)
        {
            return _intDbContext.Students
                                .Include(s => s.Contact).ThenInclude(s => s.PhoneNumbers)
                                .Include(s => s.Contact).ThenInclude(s => s.Addresses)
                                .Include(s => s.Name)
                                .Include(s => s.Contact).ThenInclude(s => s.EmailAddresses)
                                .OrderBy(s => s.StudentId)
                                .Skip(skip).Take(take).AsNoTracking().ToList();
        }
        #endregion

        #region RetrieveMergedStudents
        public IList<MuleStudentMergedData> RetriveMergedStudents(int skip = 0, int take = 500)
        {
            return _intDbContext.MuleStudentMergedData
                                .OrderBy(s => s.TertiaryID)
                                .Skip(skip).Take(take).AsNoTracking().ToList();
        }
        #endregion

        #region SendValidationErrors
        private void SendValidationErrors(string _DRAID, string correlationId, List<T2FlexMapping> invalid)
        {
            var errorList = new List<EmailMessageListItem>();
            _logger.LogInformation($"{_DRAID}, {correlationId}, Retrieving validation errors from database");
            foreach (var x in invalid)
            {
                errorList.Add(
                new EmailMessageListItem
                {
                    WustlEduId = x.PrimaryID,
                    StudentID = x.TertiaryID,
                    Name = $"{x.FirstName} {x.MiddleName} {x.LastName} {x.Suffix}",
                    Error = string.Join("\r\n", x.ValidationMessages),
                    SubClass = x.SubClassification,
                    AddressType = x.AddressType
                });
            }
            _logger.LogInformation($"{_DRAID}, {correlationId}, Sending Validation Errors via email");
            _customEmailObjects.SendCustomList(errorList, "T2Flex Student Errors");
        }
        #endregion

        #region Truncate Tables
        public void T2FlexMappingAndDataCleanup(string _DRAID, string correlationId)
        {
            _logger.LogInformation($"{_DRAID}, {correlationId}, Removing existing FlexMappings Begin");
            _intDbContext.Database.ExecuteSqlCommand("TRUNCATE TABLE FlexMappings");
            _logger.LogInformation($"{_DRAID}, {correlationId}, Removing existing FlexMappings Complete");
            _logger.LogInformation($"{_DRAID}, {correlationId}, Removing existing SISFlexData Begin");
            _intDbContext.Database.ExecuteSqlCommand("TRUNCATE TABLE SISFlexData");
            _logger.LogInformation($"{_DRAID}, {correlationId}, Removing existing SISFlexData Complete");
            _logger.LogInformation($"{_DRAID}, {correlationId}, Removing existing MuleStudentMergedData Begin");
            _intDbContext.Database.ExecuteSqlCommand("TRUNCATE TABLE MuleStudentMergedData");
            _logger.LogInformation($"{_DRAID}, {correlationId}, Removing existing MuleStudentMergedData Complete");
        }        
        #endregion
    }
}
