using EA.Mulesoft.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using wdstutopncdemog.Data;

namespace wdstutopncdemog.Queries
{
    public class StudentQuery : IStudentQuery
    {
        private readonly IntDbContext _intDbContext;

        private IList<string> _wdPncFilteredStudents = new List<string>();

        public StudentQuery(IntDbContext intDbContext)
        {
            _intDbContext = intDbContext;
        }

        #region api

        public async Task<IEnumerable<StudentV2>> Get(int skip, int take)
        {
            var wdPncFilteredStudents = (await GetCachedWdPncStudentIds())
                .Skip(skip)
                .Take(take)
            .ToList();

            return await _intDbContext.StudentsV2
                .Include(s => s.Contact)
                    .ThenInclude(s => s.EmailAddresses)
                .Include(s => s.Demographic)
                    .ThenInclude(d => d.Ethnicities)
                .Include(s => s.Demographic)
                    .ThenInclude(d => d.EthnicCategory)
                .Include(s => s.FinancialAidRecordforStudentData)
                    .ThenInclude(s => s.AcademicRecordsforStudent)
                    .ThenInclude(s => s.StudentProgramofStudyRecords)
                    .ThenInclude(s => s.EarnedCredentials)
                .Include(s => s.FinancialAidRecordforStudentData)
                    .ThenInclude(s => s.AcademicRecordsforStudent)
                    .ThenInclude(s => s.StudentProgramofStudyRecords)
                    .ThenInclude(s => s.EducationalCredentials)
                .Include(s => s.FinancialAidRecordforStudentData)
                    .ThenInclude(s => s.AcademicRecordsforStudent)
                    .ThenInclude(s => s.Registrations)
                .Include(s => s.GovernmentIds)
                .Include(s => s.Name)
                .Include(s => s.StudentFriendsandFamilyData)
                .Include(s => s.StudentProfile)
                .Include(s => s.Contact.Addresses)
                    .ThenInclude(a => a.AddressUsage)
                .Include(s => s.Contact.PhoneNumbers)
                .Include(s => s.Biographic)
                    .ThenInclude(s => s.Genders)
                .Include(s => s.Biographic.LifeEvents)
                .Include(s => s.Demographic.Citizenships)
                .Include(s => s.Name.LocalNameDetail)
                .Include(s => s.Contact.Websites)
                .Include(s => s.Biographic.FluentLanguages)
                .Include(s => s.StudentFriendsandFamilyData)
                    .ThenInclude(s => s.StudentProxyRelationshipTypes)
                .Include(s => s.StudentFriendsandFamilyData)
                    .ThenInclude(s => s.NameFriendsAndFamily)
                .Include(s => s.StudentFriendsandFamilyData)
                        .ThenInclude(s => s.Contact)
                            .ThenInclude(s => s.EmailAddresses)
                .Include(s => s.StudentFriendsandFamilyData)
                        .ThenInclude(s => s.Contact)
                            .ThenInclude(s => s.PhoneNumbers)
                .Include(s => s.StudentFriendsandFamilyData)
                        .ThenInclude(s => s.Contact)
                            .ThenInclude(s => s.Addresses)
                                .ThenInclude(s => s.AddressUsage)
                .Where(i => wdPncFilteredStudents.Contains(i.StudentId))
                    .OrderBy(s => s.StudentId)
                    .AsSplitQuery()
                    .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> HasAny(int skip, int take)
        {
            var wdPncFilteredStudents = await GetCachedWdPncStudentIds();

            return await _intDbContext.StudentsV2
                .Where(i => wdPncFilteredStudents.Contains(i.StudentId))
                    .OrderBy(s => s.StudentId)
                    .Skip(skip)
                    .Take(take)
                .AnyAsync();
        }

        #endregion api

        async Task<IEnumerable<string>> GetCachedWdPncStudentIds()
        {
            if (_wdPncFilteredStudents.IsNullOrEmpty())
                _wdPncFilteredStudents = await _intDbContext.WdPncFilteredStudents.Select(i => i.StudentId).OrderBy(studentId => studentId).ToListAsync();

            return _wdPncFilteredStudents;
        }

    }
}
