using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.StudentsV2;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using wdstutopncdemog.Data;

namespace wdstutopncdemog.Queries
{
    public class StudentFutureTermQuery : IStudentFutureTermQuery
    {
        IntDbContext _intDbContext;
        List<AcademicPeriod> _academicPeriods = new List<AcademicPeriod>();

        public StudentFutureTermQuery(IntDbContext intDbContext)
        {
            _intDbContext = intDbContext;
        }

        public async Task<DateTimeOffset?> GetStartDate(StudentV2 student)
        {
            var primaryProgramOfStudyRecord = GetPrimaryProgramOfStudyRecord(student);

            if (primaryProgramOfStudyRecord?.DeclareDate != null && DateTimeOffset.TryParse(primaryProgramOfStudyRecord?.DeclareDate, out var declareDate))
                return await GetAcademicPeriodStartDate(declareDate);

            return null;
        }

        async Task<DateTimeOffset?> GetAcademicPeriodStartDate(DateTimeOffset declareDate)
        {
            var academicPeriods = await GetOrCacheAcademicPeriods();

            var academicPeriod = GetAcademicPeriodMatchingStandardStartDate(declareDate, academicPeriods);

            academicPeriod ??= GetAcademicPeriodWithinDateRange(declareDate, academicPeriods);

            if (academicPeriod?.AcademicPeriodId?.Contains("Summer") ?? false)
                academicPeriod = GetFallAcademicPeriodAfterSummer(academicPeriod);

            if (academicPeriod != null)
                return DateTimeOffset.Parse(academicPeriod.StartDate);

            return null;
        }

        AcademicPeriod? GetFallAcademicPeriodAfterSummer(AcademicPeriod academicPeriod)
        {
            var fallAcademicPeriodId = academicPeriod?.AcademicPeriodId?.Replace("Summer", "Fall");
        
            return _academicPeriods.FirstOrDefault(x => x?.AcademicPeriodId == fallAcademicPeriodId);
        }

        AcademicPeriod? GetAcademicPeriodWithinDateRange(DateTimeOffset declareDate, List<AcademicPeriod> academicPeriods) =>
            academicPeriods
                .Where(x => x?.StandardStartDate != null && x?.StandardEndDate != null)
                .FirstOrDefault(x => DateTimeOffset.Parse(x.StandardStartDate).Date <= declareDate.Date && DateTimeOffset.Parse(x.StandardEndDate).Date >= declareDate.Date);

        AcademicPeriod? GetAcademicPeriodMatchingStandardStartDate(DateTimeOffset declareDate, List<AcademicPeriod> academicPeriods) =>
            academicPeriods
                .Where(x => x?.StandardStartDate != null && x?.StartDate != null)
                .FirstOrDefault(x => DateTimeOffset.Parse(x.StandardStartDate).Date == declareDate.Date);

        async Task<List<AcademicPeriod>> GetOrCacheAcademicPeriods()
        {
            if (_academicPeriods.IsNullOrEmpty())
                _academicPeriods = await _intDbContext.AcademicPeriods.ToListAsync();

            return _academicPeriods;
        }

        StudentProgramofStudy? GetPrimaryProgramOfStudyRecord(StudentV2 student)
        {
            var profile = student?.StudentProfile;
            var financialAidRecords = student?.FinancialAidRecordforStudentData;

            var primaryProgramOfStudyId = profile?.PrimaryProgramofStudyId;
            var primaryAcademicRecordId = profile?.PrimaryAcademicRecordId;

            if (primaryProgramOfStudyId == null
                || financialAidRecords.IsNullOrEmpty()
                || financialAidRecords.All(x => x.AcademicRecordsforStudent.IsNullOrEmpty())
                || financialAidRecords.All(x => x.AcademicRecordsforStudent.All(y => y.StudentProgramofStudyRecords.IsNullOrEmpty())))
                return null;

            var primaryAcademicRecord = financialAidRecords
                ?.SelectMany(x => x.AcademicRecordsforStudent)
                ?.FirstOrDefault(x => x.StudentRecordId == primaryAcademicRecordId);

            var primaryProgramOfStudy = primaryAcademicRecord?.StudentProgramofStudyRecords
                ?.FirstOrDefault(x => x.ProgramofStudy_id == primaryProgramOfStudyId);

            if (primaryProgramOfStudy != null)
                return primaryProgramOfStudy;

            var recordMatchingPrimaryProgramId = financialAidRecords?
                .SelectMany(x => x.AcademicRecordsforStudent)
                .SelectMany(x => x.StudentProgramofStudyRecords)
                .FirstOrDefault(x => x.ProgramofStudy_id == primaryProgramOfStudyId);

            return recordMatchingPrimaryProgramId;
        }
    }
}
