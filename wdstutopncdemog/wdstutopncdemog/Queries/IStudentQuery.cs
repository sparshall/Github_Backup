using EA.Mulesoft.Models.Domain;

namespace wdstutopncdemog.Queries
{
    public interface IStudentQuery
    {
        public Task<bool> HasAny(int skip, int take);
        public Task<IEnumerable<StudentV2>> Get(int skip, int take);
    }
}
