using EA.Mulesoft.Models.Domain;
using wdstutopncdemog.Models;

namespace wdstutopncdemog.Services.Translators
{
    public interface IDemographicsTranslationService
    {
        Task<FileOutResponse> Translate(
            string correlationId, 
            StudentV2 student, 
            IEnumerable<StudentAthleticsRecord> athleticsForBatch = null,
            IEnumerable<StudentHousing> housingForBatch = null,
            IEnumerable<StudentAcademicStatusCode> academicStatusForBatch = null,
            IEnumerable<StudentCreditHour> creditHourForBatch = null,
            IEnumerable<StudentFirstAttendenceRecord> attendanceRecordForBatch = null);
    }
}
