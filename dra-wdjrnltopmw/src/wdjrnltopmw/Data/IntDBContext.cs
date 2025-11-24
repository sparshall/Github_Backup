using Microsoft.EntityFrameworkCore;
using wdjrnltopmw.Models;

namespace wdjrnltopmw.Data
{
    public class IntDBContext : DbContext
    {
        public IntDBContext(DbContextOptions<IntDBContext> options)
            : base(options)
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .EnableSensitiveDataLogging();                
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var MaxLengthForStrings = 256;

            modelBuilder.Entity<InputToPMWebJournal>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Id).UseSqlServerIdentityColumn().ValueGeneratedOnAdd();
                b.Property(x => x.JournalNumber).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.JournalLineWID).HasColumnType("varchar(100)");
                b.Property(x => x.ProjectNumber).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Description).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.AccountingDate).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.JournalSource).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Amount).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.HardCoded1).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.HardCoded2).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.CalculatedUsingAccountingDate).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.CostCode).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.RevenueCode).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.OperationalTransaction).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Message).HasColumnType("varchar(5000)");
                b.Property(x => x.Status).HasMaxLength(MaxLengthForStrings).HasDefaultValue(JournalToPMWebStatusEnum.NotStarted.ToString());
            });

        }
        public DbSet<InputToPMWebJournal> JournalInputData { get; set; }
        public DbSet<ErrorMessageSuggestion> errorMessageSuggestions { get; set; }
    }
}
