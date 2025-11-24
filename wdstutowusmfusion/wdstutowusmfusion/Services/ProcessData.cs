using wdstutowusmfusion.Data;
using wdstutowusmfusion.Models;
using wdstutowusmfusion.Options;
using wdstutowusmfusion.Services.Interfaces;
using EA.Email;
using EA.FileIO;
using EA.Mulesoft.Models;
using EA.Mulesoft.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace wdstutowusmfusion.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;

        private readonly DRATaskOptions _taskOptions;
        private readonly DRAFileIOOptions _fileOptions;

        private readonly IStudentProviderV2 _studentProvider;

        private readonly IntDbContext _intDbContext;

        private readonly IDemographicsTransformer _studentDemographicsTransformer;

        private readonly IFileOutput<DemographicRow> _fileOutput;
        private readonly ICustomEmailObjects<WarningMessage> _emailService;

        public List<WarningMessage> Warnings = new List<WarningMessage>();

        public ProcessData(
            ILogger<ProcessData> logger,
            IOptions<DRATaskOptions> taskOptions,
            IOptions<DRAFileIOOptions> fileOptions,

            IStudentProviderV2 studentProvider,

            IntDbContext intDbContext,

            IDemographicsTransformer studentDemographicsTransformer,

            IFileOutput<DemographicRow> fileOutput,

            ICustomEmailObjects<WarningMessage> emailService
        )
        {
            _logger = logger;
            _taskOptions = taskOptions.Value;
            _fileOptions = fileOptions.Value;

            _studentProvider = studentProvider;

            _intDbContext = intDbContext;

            _studentDemographicsTransformer = studentDemographicsTransformer;

            _fileOutput = fileOutput;

            _emailService = emailService;
        }

        public int Extract(string correlationId)
        {
            try
            {
                _logger.LogInformation($"{_taskOptions.TaskID}, {correlationId}, Extract - Starting...");

                _studentProvider.SetCorrelationId(correlationId);

                var numStudents = _studentProvider.GetStudentsAsync(new StudentRequestOptionsV2() { Count = _fileOptions.PageSize }, _intDbContext).GetAwaiter().GetResult();

                _logger.LogInformation($"{_taskOptions.TaskID}, {correlationId}, Extract - Finished with '{numStudents}' Students loaded.");
                return 0;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_taskOptions.TaskID}, {correlationId}, Extract - Failed: {ex.Message}");
                throw;
            }
        }

        public int TransformData(string correlationId)
        {
            try
            {
                _logger.LogInformation($"{_taskOptions.TaskID}, {correlationId}, TransformData - Starting...");
                ClearExistingDemographicsRows(correlationId).GetAwaiter().GetResult();

                var studentWarnings = _studentDemographicsTransformer.Transform(correlationId).GetAwaiter().GetResult();
                if (studentWarnings.Any())
                    Warnings.AddRange(studentWarnings);


                _logger.LogInformation($"{_taskOptions.TaskID}, {correlationId}, TransformData - Finished with '{studentWarnings.Count()}' Warnings");
                return studentWarnings.Count();
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_taskOptions.TaskID}, {correlationId}, TransformData - Failed: {ex.Message}");
                throw;
            }
        }


        public int WriteData(string CorrelationID)
        {
            try
            {
                _logger.LogInformation($"{_taskOptions.TaskID}, {CorrelationID}, WriteData - Starting...");

                var options = new SerializeToTextFileOptions() 
                { 
                    IncludeHeader = true, 
                    OverwriteExistingFile = true, 
                    CreateEmptyFile = true, 
                    Separator = "|", 
                    Batchsize = _fileOptions.PageSize,
                    AppendToExistingFile = false   
                };
                
                _fileOutput.SerializeTableToTextFile(_intDbContext.DemographicRows, _fileOptions.OutputPath, _fileOptions.OutputFile, options);
                
                return 1;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_taskOptions.TaskID}, {CorrelationID}, WriteData - Failed: {ex.Message}");
                throw;
            }
        }

        public bool SendWarningEmail(string correlationId)
        {
            try
            {

                if (Warnings.IsNullOrEmpty())
                    return true;

                _logger.LogInformation($"{_taskOptions.TaskID}, {correlationId}, SendWarningEmail - Starting...");

                _emailService.SendCustomListAsync(Warnings);

                _logger.LogInformation($"{_taskOptions.TaskID}, {correlationId}, SendWarningEmail - Completed with '{Warnings.Count()}' warnings sent!");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_taskOptions.TaskID}, {correlationId}, SendWarningEmail - Failed with error: {ex}");
                throw;
            }
        }

        #region Helpers

        async Task ClearExistingDemographicsRows(string correlationId)
        {
            _logger.LogInformation($"{_taskOptions.TaskID}, {correlationId}, TransformData - Clearing existing DemographicsRows");

            while (await _intDbContext.DemographicRows.AnyAsync())
            {
                _intDbContext.DemographicRows.RemoveRange(_intDbContext.DemographicRows.Take(_fileOptions.PageSize));
                await _intDbContext.SaveChangesAsync();
            }

            _logger.LogInformation($"{_taskOptions.TaskID}, {correlationId}, TransformData - DemographicsRows cleared!");
        }

        #endregion Helpers
    }
}
