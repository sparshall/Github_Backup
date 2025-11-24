using archtopmwloc.Models;
using EA.Mulesoft.Models.Domain.Locations;
using Microsoft.EntityFrameworkCore;

namespace archtopmwloc.Data
{
    public class IntegrationContext : DbContext
    {
        public IntegrationContext(DbContextOptions<IntegrationContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var MaxLengthForStrings = 256;

            modelBuilder.Entity<MuleBuildingToDRABulding>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Id).UseSqlServerIdentityColumn().ValueGeneratedOnAdd();
                b.Property(x => x.AddressLine1).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.AddressLine2).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.AreaInteriorGross).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.AreaOccupiable).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.BuildingName).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.BuildingStatus).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Building_id).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.City).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.PostalCode).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Site).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.StateProvinceCode).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Message).HasColumnType("varchar(5000)");
                b.Property(x => x.Status).HasMaxLength(MaxLengthForStrings).HasDefaultValue(MulsoftLocationToPMWebStatusEnum.NotStarted.ToString());
            });


            modelBuilder.Entity<MuleFloorToDRAFloor>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Id).UseSqlServerIdentityColumn().ValueGeneratedOnAdd();
                b.Property(x => x.Floor_Id).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Building_Id).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.FloorName).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.FloorStatus).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.LocationID).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Message).HasColumnType("varchar(5000)");
                b.Property(x => x.Status).HasMaxLength(MaxLengthForStrings).HasDefaultValue(MulsoftLocationToPMWebStatusEnum.NotStarted.ToString());
            });
        }
                
        public DbSet<MuleBuildingToDRABulding> MuletoPMWebBuilding { get; set; }
        public DbSet<MuleFloorToDRAFloor> MuletoPMWebFloor { get; set; }
        public DbSet<Building> Buildings { get; set; }
        public DbSet<BuildingFloor> Floors { get; set; }
    }
}
