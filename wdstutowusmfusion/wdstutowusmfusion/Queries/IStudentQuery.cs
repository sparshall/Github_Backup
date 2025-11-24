using EA.Mulesoft.Models.Domain;

namespace wdstutowusmfusion.Queries
{
    public interface IStudentQuery
    {
        Task<IEnumerable<StudentV2>> Get(int skip, int take);
        Task<bool> HasAny(int skip);
    }
}
