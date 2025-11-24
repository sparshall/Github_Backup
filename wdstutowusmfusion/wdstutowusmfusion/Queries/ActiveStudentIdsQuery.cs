using wdstutowusmfusion.Data;

namespace wdstutowusmfusion.Queries
{
    public class ActiveStudentIdsQuery : IActiveStudentIdsQuery
    {
        IntDbContext _intDbContext;

        public ActiveStudentIdsQuery(IntDbContext intDbContext)
        {
            _intDbContext = intDbContext;
        }

        public IEnumerable<string> Get()
        {
            return _intDbContext.Students
                .Where(x => 
                    x.StudentProfile.PrimaryAcademicLevel_id.ToLower() == "g" 
                    && x.StudentProfile.LoadStatus.ToLower() == "full-time")
                .Select(x => x.StudentId)
                .ToList() ?? Enumerable.Empty<string>();
        }
    }
}
