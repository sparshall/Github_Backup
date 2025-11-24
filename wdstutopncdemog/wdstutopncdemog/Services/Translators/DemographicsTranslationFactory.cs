using Azure;
using EA.Mulesoft.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Linq;
using wdstutopncdemog.Data;
using wdstutopncdemog.Models;
using wdstutopncdemog.Options;
using wdstutopncdemog.Queries;

namespace wdstutopncdemog.Services.Translators;


/// <summary>
/// The translation factory loads student data in batches, translates it, 
/// and saves the results to the StudentDemographicsRow table.
/// </summary>
public class DemographicsTranslationFactory : IStudentDemographicsTranslationFactory
{
    ILogger<DemographicsTranslationFactory> _logger { get; }
    IDemographicsTranslationService _translationService { get; }
    IntDbContext _intDbContext { get; }
    IStudentQuery _studentQuery { get; }
    StudentFilterOptions _filterOptions { get; }
    DRATaskOptions _draTaskOptions { get; }

    List<ErrorResponse> _errorResponses = new();
    List<StudentV2> students = new();

    int BatchSize => _filterOptions.BatchSize;
    string taskID => _draTaskOptions.TaskID;
    string _correlationId = null;

    #region construction

    public DemographicsTranslationFactory(
        ILogger<DemographicsTranslationFactory> logger,
        IOptions<DRATaskOptions> dRATaskOptions,
        IOptions<StudentFilterOptions> filterOptions,
        IDemographicsTranslationService translationService,
        IStudentQuery studentQuery,
        IntDbContext intDbContext)
    {
        _logger = logger;
        _translationService = translationService;

        _draTaskOptions = dRATaskOptions.Value;
        _intDbContext = intDbContext;
        _studentQuery = studentQuery;
        _filterOptions = filterOptions.Value;
    }

    #endregion construction

    #region API
    
    public async Task<IEnumerable<ErrorResponse>> Translate(string correlationId)
    {
        SetCorrelationId(correlationId);
        await ClearDatabase();
        
        _logger.LogInformation($"{taskID}, {correlationId}, DemographicsTranslationFactory - fetching students.");

        var skip = 0;
        var take = BatchSize;

        while (await _studentQuery.HasAny(skip, take))
        {
            var students = await GetStudentBatch(skip, take);

            await ProcessBatch(students);

            skip += take;
        }

        _logger.LogInformation($"{taskID}, {correlationId}, DemographicsTranslationFactory - retrieved {students.Count} students.");
        return _errorResponses;
    }

    private async Task<IEnumerable<StudentV2>> GetStudentBatch(int skip, int take)
    {
        var timer = new Stopwatch();
        timer.Start();

        _logger.LogInformation($"{taskID}, {_correlationId}, DemographicsTranslationFactory - fetching batch of {take} students.");
        
        var studentBatch = await _studentQuery.Get(skip, take);

        timer.Stop();

        _logger.LogInformation($"{taskID}, {_correlationId}, DemographicsTranslationFactory - fetched batch of {studentBatch.Count()} students, took {timer.ElapsedMilliseconds}ms.");

        return studentBatch;
    }

    #endregion API


    #region Members

    async Task ProcessBatch(IEnumerable<StudentV2> studentBatch)
    {
        var timer = new Stopwatch();
        timer.Start();

        _logger.LogInformation($"{taskID}, {_correlationId}, DemographicsTranslationFactory - processing batch of {studentBatch.Count()} students.");

        List<FileOutResponse> responses = new List<FileOutResponse>();

        var athleticsForBatch = _intDbContext.StudentAthletics.Where(x => studentBatch.Select(x => x.StudentId).Contains(x.StudentId)).ToList();
        var housingForBatch = _intDbContext.StudentHousingRecords.Where(x => studentBatch.Select(x => x.StudentId).Contains(x.StudentId)).ToList();
        var academicStatusForBatch = _intDbContext.StudentAcademicStatusCodes.Where(x => studentBatch.Select(x => x.StudentId).Contains(x.StudentId)).ToList();
        var creditHourForBatch = _intDbContext.StudentCreditHours.Where(x => studentBatch.Select(x => x.StudentId).Contains(x.StudentId)).ToList();
        var attendanceRecordForBatch = _intDbContext.StudentFirstAttendenceRecords.Where(x => studentBatch.Select(x => x.StudentId).Contains(x.StudentId)).ToList();


        foreach (var student in studentBatch)
        {
            var response = await _translationService.Translate(
                _correlationId, 
                student, 
                athleticsForBatch, 
                housingForBatch, 
                academicStatusForBatch, 
                creditHourForBatch, 
                attendanceRecordForBatch
            );

            if (response != null)
                responses.Add(response);
        }

        timer.Stop();
        _logger.LogInformation($"{taskID}, {_correlationId}, DemographicsTranslationFactory - processed batch of {studentBatch.Count()} students, took {timer.ElapsedMilliseconds}ms.");

        await SaveSuccesses(responses);
        SaveErrors(responses);
    }

    private async Task SaveSuccesses(List<FileOutResponse> responses)
    {
        var timer = new Stopwatch();
        timer.Start();

        
        _logger.LogInformation($"{_draTaskOptions.TaskID}, {_correlationId}, DemographicsTranslationFactory - saving batch of {responses.Count} rows.");
        
        var rows = responses?.Where(x => x.Succeeded)?.Select(x => x.Row) ?? Enumerable.Empty<StudentDemographicsRow>();
        await SaveBatch(rows);


        timer.Stop();
        _logger.LogInformation($"{_draTaskOptions.TaskID}, {_correlationId}, DemographicsTranslationFactory - saved batch of {responses.Count} rows, took {timer.ElapsedMilliseconds}ms.");
    }

    private void SaveErrors(List<FileOutResponse> responses)
    {
        var errors = responses?.Where(x => !x.Succeeded)?.Select(x => x as ErrorResponse)?.ToList() ?? Enumerable.Empty<ErrorResponse>();
        _errorResponses.AddRange(errors);
    }

    async Task SaveBatch(IEnumerable<StudentDemographicsRow> rows)
    {
        try
        {
            _intDbContext.StudentDemographicsRows.AddRange(rows);
            await _intDbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError($"{taskID}, {_correlationId}, Failed persistence of translated batch");
            throw;
        }
    }

    #endregion Members

    #region Helpers
    void SetCorrelationId(string correlationId)
    {
        _correlationId = correlationId;
    }

    async Task ClearDatabase()
    {
        var timer = new Stopwatch();
        timer.Start();

        _logger.LogInformation($"{taskID}, {_correlationId}, Clearing output table '{nameof(StudentDemographicsRow)}'");

        while (await _intDbContext.StudentDemographicsRows.AnyAsync())
        {
            _intDbContext.StudentDemographicsRows.RemoveRange(await _intDbContext.StudentDemographicsRows.Take(BatchSize).ToListAsync());
            await _intDbContext.SaveChangesAsync();
        }

        timer.Stop(); 
        _logger.LogInformation($"{_draTaskOptions.TaskID}, {_correlationId}, DemographicsTranslationFactory - cleared existing demographics rows, took {timer.ElapsedMilliseconds}ms.");
    }
    #endregion Helpers
}
