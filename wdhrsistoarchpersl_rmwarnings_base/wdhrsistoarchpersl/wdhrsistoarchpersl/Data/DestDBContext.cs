using Microsoft.EntityFrameworkCore;
using EA.Mulesoft.Models.Domain;
using MimeKit;

namespace wdhrsistoarchpersl.Data
{
    public class DestDBContext : DbContext
    {
        public DestDBContext(DbContextOptions<DestDBContext> options)
           : base(options)
        {

        }
       // public DbSet<Worker>? Workers { get; set; }
        ////  public DbSet<AcademicAffiliate>? AcademicAffiliates { get; set; }
      //  public DbSet<StudentV2>? Students { get; set; }

     //   public DbSet<HousingAssignments>? housingAssignments { get; set; }

      //  public DbSet<AthleticTeam>? athleticTeam { get; set; }

      // public DbSet<AthleticTeamMembership>? athleticTeamMembership { get; set; }

      //  public DbSet<AcademicSection>? academicSections { get; set; }

    }
}
