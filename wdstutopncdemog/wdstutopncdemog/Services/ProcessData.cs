using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Options;
using EA.Email;
using wdstutopncdemog.Models;
using wdstutopncdemog.Options;
using wdstutopncdemog.Services.Translators;
using wdstutopncdemog.Services.Writers;

namespace wdstutopncdemog.Services;

public class ProcessData : IProcessData
{

    #region construction

    public IEnumerable<ErrorResponse> ExceptionLogs = new List<ErrorResponse>();

    private readonly ILogger<ProcessData> _logger;
    private readonly DRATaskOptions _draTaskOptions;
    private readonly DRAFileIOOptions _fileOptions;

    private readonly IDataRetriever _dataRetriever;
    private readonly IStudentDemographicsTranslationFactory _translator;
    private readonly ICustomEmailObjects<CustomEmailWarningMessageModel> _emailService;
    private readonly IDemographicsFileWriter _writer;

    public ProcessData(
        ILogger<ProcessData> logger,
        IOptions<DRATaskOptions> dRATaskOptions,
        IOptions<DRAFileIOOptions> draFileIOOptions,
        IDataRetriever dataRetriever,
        IStudentDemographicsTranslationFactory translator,
        IDemographicsFileWriter writer,
        ICustomEmailObjects<CustomEmailWarningMessageModel> emailService)
    {
        _logger = logger;
        _dataRetriever = dataRetriever;
        _translator = translator;
        _writer = writer;
        _emailService = emailService;

        _draTaskOptions = dRATaskOptions.Value;
        _fileOptions = draFileIOOptions.Value;

    }

    #endregion construction

    #region api

    public int Extract(string correlationId)
    {
        try
        {
            _logger.LogInformation($"{_draTaskOptions.TaskID}, {correlationId}, {nameof(Extract)} started");

            if (string.IsNullOrEmpty(correlationId))
                _logger.LogError($"{_draTaskOptions.TaskID}, {correlationId}, Correlation ID is required.");

            _dataRetriever.PopulateAllData(correlationId);

            _logger.LogInformation($"{_draTaskOptions.TaskID}, {correlationId}, {nameof(Extract)} complete.");
            return 1;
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
            _logger.LogInformation($"{_draTaskOptions.TaskID}, {correlationId}, {nameof(TransformData)} started.");


            ExceptionLogs = _translator.Translate(correlationId).GetAwaiter().GetResult() ?? new List<ErrorResponse>();


            _logger.LogInformation($"{_draTaskOptions.TaskID}, {correlationId}, {nameof(TransformData)} complete with {ExceptionLogs.Count()} exception logs.");
            return ExceptionLogs.Count();
        }
        catch (Exception ex)
        {
            _logger.LogError($"{_draTaskOptions.TaskID}, {correlationId}, TransformData Log Error. {ex.Message}\nStackTrace:\n{ex.StackTrace}");
            throw;
        }
    }

    public int WriteData(string correlationId)
    {
        try
        {
            _logger.LogInformation($"{_draTaskOptions.TaskID}, {correlationId}, {nameof(WriteData)} started.");


            var linesWritten = _writer.Write(correlationId);


            _logger.LogInformation($"{_draTaskOptions.TaskID}, {correlationId}, {nameof(WriteData)} complete with {null} records written.");
            return linesWritten;
        }
        catch (Exception ex)
        {
            _logger.LogError($"{_draTaskOptions.TaskID}, {correlationId}, {ex.Message}");
            throw;
        }
    }

    public bool SendWarningEmail(string correlationId)
    {
        try
        {
            _logger.LogInformation($"{_draTaskOptions.TaskID}, {correlationId}, {nameof(SendWarningEmail)} started.");

            if (!ExceptionLogs?.Any() ?? false) return false;


            _emailService.SendCustomListAsync(GetWarningEmails());


            _logger.LogInformation($"{_draTaskOptions.TaskID}, {correlationId}, {nameof(SendWarningEmail)} complete with {0} exception logs sent.");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"{_draTaskOptions.TaskID}, {correlationId}, {ex.Message}");
            throw;
        }
    }

    #endregion api

    #region Helpers
    IList<CustomEmailWarningMessageModel> GetWarningEmails() =>
        ExceptionLogs
            .Where(e => e != null && e.Error != null && e.Error.Log != null)
            .Select(e => CustomEmailWarningMessageModel.FromLog(e.Error.Log))
            .ToList();

    #endregion Helpers
}
