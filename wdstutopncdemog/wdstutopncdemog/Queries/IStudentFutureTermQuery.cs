using EA.Mulesoft.Models.Domain;

namespace wdstutopncdemog.Queries
{
    public interface IStudentFutureTermQuery
    {
        Task<DateTimeOffset?> GetStartDate(StudentV2 student);
    }
}
