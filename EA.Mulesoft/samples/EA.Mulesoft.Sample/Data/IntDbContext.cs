using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Financial;
using EA.Mulesoft.Models.Domain.FinancialGrants;
using EA.Mulesoft.Models.Domain.FinancialProjects;
using EA.Mulesoft.Models.Domain.Locations;
using EA.Mulesoft.Models.Domain.Organizations;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft.SampleProject.Data
{
    public class IntDbContext : DbContext
    {
        public IntDbContext(DbContextOptions<IntDbContext> options) : base(options)
        {
            Database.SetCommandTimeout(30);
        }

        public DbSet<AcademicAffiliate> AcademicAffiliates { get; set; }

        public DbSet<AcademicUnit> AcademicUnits { get; set; }

        public DbSet<Building> Buildings { get; set; }

        public DbSet<CostCenterHierarchy> CostCenterHierarchies { get; set; }

        public DbSet<BuildingFloor> Floors { get; set; }

        public DbSet<Journal> Journals { get; set; }

        public DbSet<PersonId> PersonIds { get; set; }

        public DbSet<BuildingRoom> Rooms { get; set; }

        public DbSet<Student> Students { get; set; }

        public DbSet<Supplier> Suppliers { get; set; }

        public DbSet<Worker> Workers { get; set; }

        public DbSet<StudentV2> StudentsV2 { get; set; }

        public DbSet<AcademicCourse> Courses { get; set; }

        public DbSet<AcademicSection> Sections { get; set; }

        public DbSet<AcademicPeriod> Periods { get; set; }

        public DbSet<AcademicPeriodDetail> PeriodDetails { get; set; }

        public DbSet<HousingAssignments> HousingAssignments { get; set; }

        public DbSet<AthleticTeam> AthleticTeams { get; set; }

        public DbSet<AthleticTeamMembership> AthleticTeamMemberships { get; set; }

        public DbSet<AcademicProgram> AcademicPrograms { get; set; }

        public DbSet<AcademicProgramDetail> AcademicProgramDetails { get; set; }

        public DbSet<Location> Locations { get; set; }

        public DbSet<Grant> Grants { get; set; }

        public DbSet<Project> Projects { get; set; }

        public DbSet<BadgeMaster> BadgeMaster { get; set; }

        public DbSet<StudentImmigration> StudentImmigration { get; set; }
    }
}
