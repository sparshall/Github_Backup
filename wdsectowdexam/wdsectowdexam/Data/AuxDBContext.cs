using Microsoft.EntityFrameworkCore;

namespace wdsectowdexam.Data
{
    public class AuxDBContext : DbContext
    {
        public AuxDBContext(DbContextOptions<AuxDBContext> options)
        : base(options)
        {
        }

        public DbSet<ExamDaysAndTimes> ExamDaysAndTimes { get; set; }
        public DbSet<MeetingPatternMapping> MeetingPatternMappings { get; set; }
        public DbSet<BlockScheduledCourse> BlockScheduledCourses { get; set; }
    }
}