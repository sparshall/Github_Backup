using EA.Mulesoft.Models.Domain.StudentsV2;

namespace wdstutopncdemog.Queries
{
    public interface IStudentOutdatedQuery
    {
        Task<bool> IsOutdated(StudentProfile studentProfile);
    }
}