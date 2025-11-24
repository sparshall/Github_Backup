using EA.Mulesoft.Models.Domain;
using wdstutopncdemog.Models;
using wdstutopncdemog.Extensions;
using wdstutopncdemog.Services.Builders;
using wdstutopncdemog.Queries;
namespace wdstutopncdemog.Services.Translators;


/// <summary>
/// The DemographicsTranslationService selects relevant student records from the integration database's batches,
/// then uses the IDemographicsRowBuilder to build a row of student demographic data.
/// </summary>
public class DemographicsTranslationService : IDemographicsTranslationService
{
    private readonly IDemographicsRowBuilder _builder;
    private readonly IStudentOutdatedQuery _studentOutdatedQuery;
    private readonly IStudentFutureTermQuery _studentFutureTermQuery;

    public DemographicsTranslationService(IDemographicsRowBuilder builder, IStudentOutdatedQuery studentOutdatedQuery, IStudentFutureTermQuery studentFutureTermQuery)
    {
        _builder = builder;
        _studentOutdatedQuery = studentOutdatedQuery;
        _studentFutureTermQuery = studentFutureTermQuery;
    }

    public async Task<FileOutResponse> Translate(
        string correlationId,
        StudentV2 student,
        IEnumerable<StudentAthleticsRecord> athleticsForBatch = null,
        IEnumerable<StudentHousing> housingForBatch = null,
        IEnumerable<StudentAcademicStatusCode> academicStatusForBatch = null,
        IEnumerable<StudentCreditHour> creditHourForBatch = null,
        IEnumerable<StudentFirstAttendenceRecord> attendanceRecordForBatch = null)
    {
        try
        {
            var athletics = athleticsForBatch?.FirstOrDefault(a => a.StudentId == student.StudentId);
            var housing = housingForBatch?.FirstOrDefault(h => h.StudentId == student.StudentId);
            var academicStatus = academicStatusForBatch?.FirstOrDefault(a => a.StudentId == student.StudentId);
            var creditHour = creditHourForBatch?.FirstOrDefault(c => c.StudentId == student.StudentId);
            var studentFirstAttendenceRecord = attendanceRecordForBatch?.FirstOrDefault(f => f.StudentId == student.StudentId);
            var isOutdated = await _studentOutdatedQuery.IsOutdated(student?.StudentProfile);
            var futureTermStartDate = isOutdated ? await _studentFutureTermQuery.GetStartDate(student) : null;
            
            var row = _builder.Build(student, housing, athletics, studentFirstAttendenceRecord, academicStatus, creditHour, futureTermStartDate, isOutdated);


            return new SuccessResponse(row.TruncateStringsToMaxLength());
        }
        catch (Exception ex)
        {
            return new ErrorResponse(new TranslationException(student.StudentId, correlationId, ex));
        }
    }
}
