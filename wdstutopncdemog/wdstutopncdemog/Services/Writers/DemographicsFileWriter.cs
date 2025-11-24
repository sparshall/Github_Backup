using EA.FileIO;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using wdstutopncdemog.Data;
using wdstutopncdemog.Models;
using wdstutopncdemog.Options;
using wdstutopncdemog.Services.Builders;

namespace wdstutopncdemog.Services.Writers
{
    /// <summary>
    /// The DemographicsFileWriter class writes batches of student demographic data 
    /// from the StudentDemographicsRow table in the integration database to the 'OutputFile'.
    /// </summary>
    public class DemographicsFileWriter : IDemographicsFileWriter
    {
        ILogger<DemographicsFileWriter> _logger;
        DRAFileIOOptions _options;

        IntDbContext _intDbContext;
        IFileOutput<StudentDemographicsRow> _fileOutput;

        int _pageSize;
        private readonly IDemographicsRowBuilder _rowBuilder;

        public DemographicsFileWriter(
            ILogger<DemographicsFileWriter> logger,
            IOptions<StudentFilterOptions> filterOptions,
            IOptions<DRAFileIOOptions> options,
            IntDbContext context,
            IFileOutput<StudentDemographicsRow> fileOutput)
        {
            _logger = logger;
            _options = options?.Value;
            _intDbContext = context;
            _fileOutput = fileOutput;
            _pageSize = filterOptions?.Value?.BatchSize ?? 500;
        }

        public int Write(string correlationId)
        {
            try
            {
                _logger.LogInformation($"'{correlationId}' StudentDemographicsFileWriter - Writing student profile file from StudentDemographicFileRow table in the integration database");

                var skip = 0;
                var totalLinesWritten = 0;

                if (_intDbContext.StudentDemographicsRows.IsNullOrEmpty())
                    WriteBatch(skip);

                while (_intDbContext.StudentDemographicsRows.OrderBy(x => x.AccountNumber).Skip(skip).Any())
                {
                    totalLinesWritten += WriteBatch(skip);
                    skip += _pageSize;
                }

                _logger.LogInformation($"'{correlationId}' StudentDemographicsFileWriter - Finished writing student course file with '{totalLinesWritten}' lines written.");
                return totalLinesWritten;
            }
            catch (Exception ex)
            {
                var outputPath = _options?.OutputPath;
                var outputFile = _options?.OutputFile;

                _logger.LogError($"'{correlationId}' StudentDemographicsFileWriter - Error occurred writing student profile file to {outputPath}{outputFile}: {ex}");
                throw;
            }
        }

        int WriteBatch(int skip)
        {
            var studentDemographicsDatabaseRows = _intDbContext.StudentDemographicsRows.OrderBy(x => x.AccountNumber).Skip(skip).Take(_pageSize);

            var outputPath = _options?.OutputPath;
            var outputFile = _options?.OutputFile;

            var options = GetOptions(isFirstTake: skip == 0);

            var fileRows = studentDemographicsDatabaseRows;

            _fileOutput.SerializeCollectionToTextFile(fileRows, outputPath, outputFile, options);

            return studentDemographicsDatabaseRows.Count();
        }

        SerializeToTextFileOptions GetOptions(bool isFirstTake)
        {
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

            if (isFirstTake)
            {
                options.AppendToExistingFile = false;
                options.OverwriteExistingFile = true;
                options.IncludeHeader = true;
            }

            return options;
        }
    }
}
