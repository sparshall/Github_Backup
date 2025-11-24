
namespace wdstutowusmfusion.Queries
{
    public class StudentIdsToBuildQuery : IStudentIdsToBuildQuery
    {
        IActiveStudentIdsQuery _activeStudentIdsQuery;
        IStudentLastActiveTable _studentsLastActiveTable;


        public StudentIdsToBuildQuery(IActiveStudentIdsQuery activeStudentIdsQuery, IStudentLastActiveTable studentsLastActiveTable) 
        {
            _activeStudentIdsQuery = activeStudentIdsQuery;
            _studentsLastActiveTable = studentsLastActiveTable;
        }

        public IEnumerable<string> GetAllStudentIdsToBuild()
        {
            var activeStudentIds = _activeStudentIdsQuery.Get() ?? Enumerable.Empty<string>();

            _studentsLastActiveTable.SaveActiveStudents(activeStudentIds);

            var studentsInGracePeriod = _studentsLastActiveTable.GetStudentsInGracePeriod() ?? Enumerable.Empty<string>();

            return activeStudentIds.Concat(studentsInGracePeriod).Distinct().OrderBy(x => x).ToList();
        }
    }
}
