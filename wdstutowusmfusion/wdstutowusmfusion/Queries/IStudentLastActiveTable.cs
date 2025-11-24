namespace wdstutowusmfusion.Queries
{
    public interface IStudentLastActiveTable
    {
        IEnumerable<string> GetStudentsInGracePeriod();
        void SaveActiveStudents(IEnumerable<string> activeStudentIds);
    }
}
