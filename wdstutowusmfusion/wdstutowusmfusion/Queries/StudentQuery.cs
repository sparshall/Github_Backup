using wdstutowusmfusion.Data;
using EA.Mulesoft.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace wdstutowusmfusion.Queries
{
    public class StudentQuery : IStudentQuery
    {

        IStudentIdsToBuildQuery _studentIdsToBuildQuery;
        IntDbContext _intDbContext;

        public StudentQuery(IStudentIdsToBuildQuery studentIdsToBuildQuery, IntDbContext intDbContext)
        {
            _studentIdsToBuildQuery = studentIdsToBuildQuery;
            _intDbContext = intDbContext;
        }

        public async Task<bool> HasAny(int skip)
        {
            return !(await Get(skip, take: 1)).IsNullOrEmpty();
        }

        public async Task<IEnumerable<StudentV2>> Get(int skip, int take)
        {
            var studentIdsToBuild = GetOrCacheStudentIdsToBuild();
            if (studentIdsToBuild.IsNullOrEmpty()) return Enumerable.Empty<StudentV2>();

            var studentIdsInBatch = studentIdsToBuild.Skip(skip).Take(take).ToList();
            if (studentIdsInBatch.IsNullOrEmpty()) return Enumerable.Empty<StudentV2>();

            return await _intDbContext.Students
                .Where(x => studentIdsInBatch.Contains(x.StudentId))
                    .Include(s => s.Name)
                    .Include(s => s.StudentProfile)
                    .Include(s => s.Contact)
                        .ThenInclude(c => c.EmailAddresses)
                    .Include(s => s.Contact)
                        .ThenInclude(c => c.PhoneNumbers)
                    .Include(s => s.Biographic)
                        .ThenInclude(b => b.LifeEvents)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();
        }

        IEnumerable<string> _cachedStudentIdsToBuild = new List<string>();
        IEnumerable<string>? GetOrCacheStudentIdsToBuild()
        {
            if (_cachedStudentIdsToBuild.IsNullOrEmpty())
                _cachedStudentIdsToBuild = _studentIdsToBuildQuery.GetAllStudentIdsToBuild().OrderBy(x => x).Distinct().ToList();

            return _cachedStudentIdsToBuild ?? Enumerable.Empty<string>();
        }
    }
}
