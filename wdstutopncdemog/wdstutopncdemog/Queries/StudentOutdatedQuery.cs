using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.StudentsV2;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using wdstutopncdemog.Data;

namespace wdstutopncdemog.Queries
{
    public class StudentOutdatedQuery : IStudentOutdatedQuery
    {
        IntDbContext _intDbContext;

        List<AcademicPeriod> _academicPeriods = new List<AcademicPeriod>();

        public StudentOutdatedQuery(IntDbContext intDbContext)
        {
            _intDbContext = intDbContext;
        }

        public async Task<bool> IsOutdated(StudentProfile? studentProfile)
        {
            var lastActiveDate = await GetLastActiveDate(studentProfile);

            if (lastActiveDate == null)
                return false;

            return lastActiveDate.Value <= DateTimeOffset.Now.AddDays(-365);
        }

        async Task<DateTimeOffset?> GetLastActiveDate(StudentProfile? studentProfile)
        {
            var lastAcademicPeriodStartDate = await GetLastAcademicPeriodStartDate(studentProfile);
            if (lastAcademicPeriodStartDate != null)
                return lastAcademicPeriodStartDate;

            if (studentProfile?.ConferralDate != null && studentProfile.ConferralDate != default(DateTimeOffset))
                return studentProfile.ConferralDate.Value;

            if(studentProfile?.FirstAttendanceDate != null && studentProfile.FirstAttendanceDate != default(DateTimeOffset))
                return studentProfile.FirstAttendanceDate.Value;

            return null;
        }

        async Task<DateTimeOffset?> GetLastAcademicPeriodStartDate(StudentProfile? studentProfile)
        {
            var academicPeriods = await GetOrCacheAcademicPeriods();

            var lastAcademicPeriodId = studentProfile?.LastAcademicPeriodId;
            if (lastAcademicPeriodId == null) 
                return null;

            var academicPeriod = academicPeriods.Where(ap => ap.AcademicPeriodId == lastAcademicPeriodId).FirstOrDefault();

            if (academicPeriod != null && academicPeriod?.StartDate != null && DateTimeOffset.TryParse(academicPeriod.StartDate, out var startDate))
                return startDate;

            return null;
        }

        async Task<IEnumerable<AcademicPeriod>> GetOrCacheAcademicPeriods()
        {
            if (! _academicPeriods.IsNullOrEmpty()) 
                return _academicPeriods;

            var academicPeriods = await _intDbContext.AcademicPeriods.ToListAsync();

            _academicPeriods = academicPeriods;
    
            return academicPeriods;
        }
    }
}
