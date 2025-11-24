using Microsoft.Extensions.Options;
using wdstutowusmfusion.Models;
using wdstutowusmfusion.Options;
using wdstutowusmfusion.Queries;

namespace wdstutowusmfusion.Data
{
    public class StudentLastActiveTable : IStudentLastActiveTable
    {
        AuxDbContext _auxDbContext;

        int _gracePeriodInDays = 30; 

        public StudentLastActiveTable(IOptions<DRAFileIOOptions> draFileOptions, AuxDbContext auxDbContext) 
        {
            _gracePeriodInDays = draFileOptions?.Value?.GracePeriodWindowInDays ?? 30;
            _auxDbContext = auxDbContext;
        }

        public IEnumerable<string> GetStudentsInGracePeriod()
        {
            var minimumTimeLastBuiltForGracePeriod = DateTime.UtcNow.AddDays(-_gracePeriodInDays).Date;

            return _auxDbContext.StudentTimeLastActiveRows
                .Where(x => x.TimeLastActive >= minimumTimeLastBuiltForGracePeriod)
                .Select(x => x.StudentId)
            .ToList() ?? Enumerable.Empty<string>();
        }

        public void SaveActiveStudents(IEnumerable<string> activeStudentIds)
        {
            var studentTimeLastActiveRows = activeStudentIds.Select(studentId => new StudentTimeLastActiveRow
            {
                StudentId = studentId,
                TimeLastActive = DateTime.UtcNow
            });

            CreateOrUpdateRows(studentTimeLastActiveRows);
        }

        private void CreateOrUpdateRows(IEnumerable<StudentTimeLastActiveRow> studentTimeLastActiveRows)
        {
            var studentIdsToRemove = studentTimeLastActiveRows.Select(x => x.StudentId).ToList();

            var rowsToRemove = _auxDbContext.StudentTimeLastActiveRows
                .Where(x => studentIdsToRemove.Contains(x.StudentId))
                .ToList();


            _auxDbContext.StudentTimeLastActiveRows.RemoveRange(rowsToRemove);
            _auxDbContext.SaveChanges();


            _auxDbContext.StudentTimeLastActiveRows.AddRange(studentTimeLastActiveRows);
            _auxDbContext.SaveChanges();
        }
    }
}
