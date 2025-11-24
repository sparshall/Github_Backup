using EA.Email;
using EA.FileIO;
using EA.TaskRunner.Exceptions;
using Microsoft.Extensions.Options;
using System.Data;
using System.Diagnostics;
using wdsectowdexam.Data;
using wdsectowdexam.Models;
using wdsectowdexam.Options;

namespace wdsectowdexam.Services
{
    public class ProcessData : IProcessData
    {
        public static List<EmailWarningMessage> WARNING_MESSAGE { get; private set; }

        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly IFileOutput<ExamDestinationRecord> _fileOutput;
        private readonly IFileInput<ExamSourceRecord> _fileInput;
        private readonly ICustomEmailObjects<EmailWarningMessage> _emailService;
        private readonly IntDbContext _intDbContext;
        private readonly TINTDBContext _tintdbContext;
        private readonly AuxDBContext _auxDBContext;

        long _duration = 0;
        int _processedCount = 0;
        int _take;

        public ProcessData(ILogger<ProcessData> logger,
            IOptions<DRATaskOptions> dRATaskOptions,
            IOptions<DRAFileIOOptions> draFileIOOptions,
            ICustomEmailObjects<EmailWarningMessage> emailService,
            IntDbContext intDbContext,
            TINTDBContext tintdbContext,
            AuxDBContext auxDBContext,
            IFileOutput<ExamDestinationRecord> fileOutput,
            IFileInput<ExamSourceRecord> fileInput
            )
        {
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;
            _dRAFileIOOptions = draFileIOOptions.Value;
            _emailService = emailService;
            _intDbContext = intDbContext;
            _tintdbContext = tintdbContext;
            _auxDBContext = auxDBContext;
            _fileOutput = fileOutput;
            _fileInput = fileInput;
            _take = _dRAFileIOOptions.FileIOPageSize;
        }

        public int Extract(string correlationId)
        {
            try
            {
                _duration = Measure(() =>
                {
                    IList<string> errors;
                    var records = _fileInput.TryDeserializeTextFileToCollection(_dRAFileIOOptions.InputPath, _dRAFileIOOptions.InputFile, out errors);

                    if (!records.Any() && errors.Any())
                    {
                        _logger.LogWarning($"{_draTaskOptions.TaskID}, {correlationId}: Unable to retrieve exam records from csv, either due to  missing or corrupt file.", errors);
                        SendFileCorruptionEmail();
                        return;
                    }
                    else if (records.Any())
                    {
                        if (errors.Any())
                        {
                            _logger.LogWarning($"{_draTaskOptions.TaskID}, {correlationId}: Exam records from csv, contains corrupt data.", errors);
                            SendFileCorruptionEmail();
                        }

                        _intDbContext.Truncate<ExamSourceRecord>();
                        _intDbContext.ExamSourceRecords.AddRange(records);
                        _processedCount = _intDbContext.SaveChanges();
                    }
                });

                _logger.LogInformation($"{_draTaskOptions.TaskID}, {correlationId}, Records successfully extracted with count {_processedCount}. Running Time: {_duration}ms");

                return _processedCount;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {correlationId}:  Unable to process input file. An error occurred when processing the file. {ex.InnerException?.Message ?? ex.Message}");
                throw new DRAWarningException($"{_draTaskOptions.TaskID}, {correlationId}: Unable to process input file. An error occurred when processing the file. {ex.InnerException?.Message ?? ex.Message}", warnings: default!);
            }
        }

        public bool SendWarningEmail(string correlationId)
        {
            try
            {
                if (WARNING_MESSAGE.Any())
                {
                    _emailService.SendCustomList(WARNING_MESSAGE, headerText: "One or more records appear to have errors and could not be processed. \r\nSee the attached validation results.", title: "Final Exam Date/Time Assignment Errors");

                    _logger.LogInformation($"{_draTaskOptions.TaskID}, {correlationId}, Task: Finished Processing, Overall Results WARNING: There are {WARNING_MESSAGE.Count} rows that failed to process and sent a validation email");
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {correlationId}, {ex.Message}");
                throw;
            }
        }

        public int TransformData(string correlationId)
        {
            try
            {
                return _processedCount;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {correlationId}, {ex.Message}");
                throw;
            }
        }

        public int WriteData(string correlationId)
        {
            try
            {
                int skip = 0;
                int fileCount = 0;
                bool isFirst = true;

                WARNING_MESSAGE = new List<EmailWarningMessage>();

                _duration = Measure(() =>
                {
                    if (_processedCount > 0)
                    {
                        for (int i = 0; i < (_processedCount / _take) + 1; i++)
                        {
                            if (i > 0) { isFirst = false; }

                            fileCount += WriteRecordsToFile(TransformData(skip, _take), isFirst);

                            skip = _take * (i + 1);
                        }
                    }
                });

                _logger.LogInformation($"{_draTaskOptions.TaskID}, {correlationId}, Records {fileCount} successfully written to file. Running Time: {_duration}ms");

                return fileCount;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {correlationId}, {ex.Message}");

                throw;
            }
        }

        /// <summary>
        /// Writes a pipe-separated file containing the result of the transformations from <see cref="ExamSourceRecord"/>.
        /// </summary>
        /// <param name="destinationRecords"> A collection of ExamDestinationRecord to write to file.</param>
        /// <param name="isFirstTake">Determines if this is the first time the record is being written to file.</param>
        private int WriteRecordsToFile(IEnumerable<ExamDestinationRecord> destinationRecords, bool isFirstTake)
        {

            if (destinationRecords == null || !destinationRecords.Any())
            {
                return 0;
            }

            //default options
            var options = new SerializeToTextFileOptions
            {
                AppendToExistingFile = true,
                CreateEmptyFile = false,
                IncludeHeader = false,
                LineQualifier = Environment.NewLine,
                OverwriteExistingFile = false,
                Separator = "|",
                TextQualifier = "\"",
                DateTimeFormat = DateTimeFormats.AppendYearMonthDay
            };

            //reset if first run
            if (isFirstTake)
            {
                options.AppendToExistingFile = false;
                options.OverwriteExistingFile = true;
                options.IncludeHeader = true;
            }

            _fileOutput.SerializeCollectionToTextFile(destinationRecords,
                _dRAFileIOOptions.OutputPath, _dRAFileIOOptions.OutputFile, options);

            return destinationRecords.Count();
        }


        private IEnumerable<ExamDestinationRecord> TransformData(int skip, int take)
        {
            var courseMappings = _auxDBContext.BlockScheduledCourses.AsEnumerable();
            var meetingPatternMappings = _auxDBContext.MeetingPatternMappings.AsEnumerable();

            var examRecords = _intDbContext.ExamSourceRecords.OrderBy(x => x.ID).Skip(skip).Take(take).ToList();

            // If this matches, then it is a Block Exam
            var blockExamsAndCourseMappingsBySection = examRecords
                .Join(courseMappings,
                    esr => new { CourseNumber = esr.CourseNumber.ToLower(), CourseSubjectRefID = esr.CourseSubjectRefID.ToLower() },
                    bsc => new { CourseNumber = bsc.CRSNo.ToLower(), CourseSubjectRefID = bsc.Subject.ToLower() },
                    (esr, cem) => new { blockExam = esr, courseMappings = cem })
                .DistinctBy(x => x.blockExam.ID)
                .ToDictionary(key => key.blockExam.CourseSectionRefID, value => value);

            var nonBlockExamsBySectionReference = examRecords.Except(blockExamsAndCourseMappingsBySection.Values
                .Select(x => x.blockExam), ExamSourceRecord.Comparer)
                .GroupBy(x => x.CourseSectionRefID)
                .ToDictionary(grp => grp.Key, grp => grp.ToList());
            if (nonBlockExamsBySectionReference != null && nonBlockExamsBySectionReference.Any())
            {
                // Perhaps it may be a Final Exam (based on records with a single Meeting Pattern)
                var meetingPatternBlockExams = nonBlockExamsBySectionReference.Where(x => x.Value.Count == 1).SelectMany(x => x.Value);
                // If this matches, then it is a Final Exam
                var finalExamsAndMeetingPatternMappingsBySection = meetingPatternBlockExams
                    .Join(meetingPatternMappings,
                        esr => new { Day = esr.MeetingDayPattern.ToLower(), BeginTime = esr.FormattedMilitaryStartTime, EndTime = esr.FormattedMilitaryEndTime },
                        mpm => new { Day = mpm.Days.ToLower(), BeginTime = mpm.ExamBeginTime.ToString(), EndTime = mpm.ExamEndTime.ToString() },
                        (esr, cem) => new { finalExam = esr, meetingPatternMappings = cem })
                    .DistinctBy(x => x.finalExam.ID)
                    .ToDictionary(key => key.finalExam.CourseSectionRefID, value => value);

                // Ensure unique course codes to fetch exam days and times.
                var examCodes = blockExamsAndCourseMappingsBySection.Values.Select(x => x.courseMappings.ExamCode)
                    .Union(finalExamsAndMeetingPatternMappingsBySection.Values.Select(x => x.meetingPatternMappings.ExamCode))
                    .ToHashSet();

                var examDaysAndTimesByKey = _auxDBContext.ExamDaysAndTimes.Where(x => examCodes.Contains(x.Code)).ToDictionary(key => key.Code, value => value);

                // Add to error list:
                // records with multiple meeting patterns
                // records with missing exam day
                var missingExamDaysAndTimes = examCodes.Except(examDaysAndTimesByKey.Keys);

                WARNING_MESSAGE = nonBlockExamsBySectionReference
                        .Where(x => x.Value.Count > 1)
                        .SelectMany(x => x.Value)
                        .DistinctBy(x => x.CourseSectionRefID)
                        .Select(x => EmailWarningMessage.Transform(x, true))
                    .Union(blockExamsAndCourseMappingsBySection
                            .Where(x => missingExamDaysAndTimes
                            .Contains(x.Value.courseMappings.ExamCode))
                            .Select(x => x.Value.blockExam)
                            .DistinctBy(x => x.CourseSectionRefID)
                        .Union(finalExamsAndMeetingPatternMappingsBySection
                            .Where(x => missingExamDaysAndTimes
                            .Contains(x.Value.meetingPatternMappings.ExamCode))
                            .Select(x => x.Value.finalExam))
                            .DistinctBy(x => x.CourseSectionRefID)
                        .Select(x => EmailWarningMessage.Transform(x, false)))
                    .ToList();
;
                // Transform the record
                return blockExamsAndCourseMappingsBySection.Select(x => new ExamDestinationRecord
                {
                    // Block Exam
                    SpreadsheetKey = x.Value.blockExam.ID,
                    ScheduledAssessmentRefID = x.Value.blockExam.ScheduledAssessmentRefID,
                    SectionRefID = x.Value.blockExam.CourseSectionRefID,
                    Date = examDaysAndTimesByKey[blockExamsAndCourseMappingsBySection[x.Key].courseMappings.ExamCode].BeginDate.Date.ToString("yyyy-MM-ddTHH:mm:ss.fff"),
                    StartTime = examDaysAndTimesByKey[blockExamsAndCourseMappingsBySection[x.Key].courseMappings.ExamCode].BeginDate.ToString("HH:mm:ss"),
                    EndTime = examDaysAndTimesByKey[blockExamsAndCourseMappingsBySection[x.Key].courseMappings.ExamCode].EndDate.ToString("HH:mm:ss"),
                    CourseAssessmentType = x.Value.blockExam.ScheduledAssessmentType
                }).Union(finalExamsAndMeetingPatternMappingsBySection.Select(x => new ExamDestinationRecord
                {
                    // Final Exam
                    SpreadsheetKey = x.Value.finalExam.ID,
                    ScheduledAssessmentRefID = x.Value.finalExam.ScheduledAssessmentRefID,
                    SectionRefID = x.Value.finalExam.CourseSectionRefID,
                    Date = examDaysAndTimesByKey[finalExamsAndMeetingPatternMappingsBySection[x.Key].meetingPatternMappings.ExamCode].BeginDate.Date.ToString("yyyy-MM-ddTHH:mm:ss.fff"),
                    StartTime = examDaysAndTimesByKey[finalExamsAndMeetingPatternMappingsBySection[x.Key].meetingPatternMappings.ExamCode].BeginDate.ToString("HH:mm:ss"),
                    EndTime = examDaysAndTimesByKey[finalExamsAndMeetingPatternMappingsBySection[x.Key].meetingPatternMappings.ExamCode].EndDate.ToString("HH:mm:ss"),
                    CourseAssessmentType = x.Value.finalExam.ScheduledAssessmentType
                }));
            }

            return Enumerable.Empty<ExamDestinationRecord>();
        }


        #region Timer Helper
        private static long Measure(Action doWork)
        {
            Stopwatch watch = Stopwatch.StartNew();
            doWork();
            watch.Stop();
            return watch.ElapsedMilliseconds;
        }

        private void SendFileCorruptionEmail()
        {
            var title = "Final Exam Date/Time Assignment Errors";

            var subject = "INT013_WDSectoWDExam Inbound File - Missing or Empty file";

            var message = @"
            The process that moves WUGO Student Group Data to EMS received either no file from WUGO or a file with corrupt data.  
            We used the Student Group Data from the most recent good file to load into EMS.
            Please create a ticket with ProdOps and ask them to review the Autosys job SIPD_PRESENCE_MEMBERSHIP_FTP which is the job that downloads this file from WUGO.";

            _emailService.SendCustomList(new List<EmailWarningMessage>(), headerText: message, subject: subject, title: title);
        }
        #endregion
    }
}