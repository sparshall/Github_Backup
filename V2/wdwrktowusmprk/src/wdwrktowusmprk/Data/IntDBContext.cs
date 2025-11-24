using EA.Mulesoft.Models.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using wdwrktowusmprk.Models;

namespace wdwrktowusmprk.Data
{
    public class IntDBContext : DbContext
    {
        public IntDBContext(DbContextOptions<IntDBContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var MaxLengthForStrings = 256;

            modelBuilder.Entity<WorkerToWUSMParking>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.Id).UseSqlServerIdentityColumn().ValueGeneratedOnAdd();
                b.Property(x => x.OWRecord).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.SSN).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.EmployeeID).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.DL).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.DLState).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.DLType).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.DriversLicenseExpiredate).HasMaxLength(MaxLengthForStrings);  
                b.Property(x => x.LegalLastName).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.LegalFirstName).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.MiddleName).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.SuffixName).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.DOB).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.AgencyCode).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.PersonType).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.EmailAddress1).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.EmailAddress2).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.EmailAddress3).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.BusinessPhone).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.BusinessExt).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.MobilePhone).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.MobileExt).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Pager).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Newline1).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.OARecord).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.UserDefined1).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.UserDefined2).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.UserDefined3).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.UserDefined4).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.UserDefined5).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.NewLine2).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.ADRecord).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Block).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Street).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Suffix).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Direction).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Apt).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.City).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.State).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Zip).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Country).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.HomePhone).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.AddressType).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.BillingFlag).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.AddressLine2).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.NewLine3).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.AARecord).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.CID).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.FBI).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.FingerPrintCode).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.MiscID).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.MiscState).HasMaxLength(MaxLengthForStrings);
                b.Property(X => X.MiscIDType).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.MiscIDExpire).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.PlaceofBirthCity).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.PlaceofBirthState).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.PlaceofBirthCountry).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Employer).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Occupation).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.SchoolName).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.TatooLocation).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.TatooDescription).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.SID).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Newline4).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.OSRecord).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Code).HasMaxLength(MaxLengthForStrings);
                b.Property(x => x.Description).HasMaxLength(MaxLengthForStrings);
                b.Property(e => e.Message).IsUnicode(false);
                b.Property(x => x.Message).HasColumnType("varchar(5000)");
                b.Property(x => x.Status).HasMaxLength(MaxLengthForStrings).HasDefaultValue(WorkerToWUSMParkingStatusEnum.NotStarted.ToString());
            });
        }
        public EndpointRunDate GetLastRunDateTime(string endpointName)
        {
            var returnValue = EndpointRunDates
                .Where(h => string.Equals(h.EndpointName, endpointName, StringComparison.InvariantCultureIgnoreCase))
               // .OrderByDescending(h => h.LastRunDateTime)
               .OrderByDescending(h => h.Id)
                .FirstOrDefault() ??
            // ======= If Null, Empty Run Date for Endpoint =======
                new EndpointRunDate
                {
                    EndpointName = endpointName
                };
            return returnValue;
        }

        public void AddLastRunDate(string correlationId, string endpointName, DateTime lastRunDateTime)
        {
            var lastRunDate = new EndpointRunDate
            {
                CorrelationId = correlationId,
                EndpointName = endpointName,
                LastRunDateTime = lastRunDateTime
            };
            EndpointRunDates.Add(lastRunDate);
        }
        
        public DbSet<EndpointRunDate> EndpointRunDates { get; set; }
        public DbSet<WorkerToWUSMParking> WorkerToWUSMParking { get; set; }
        public DbSet<Worker> Workers { get; set; }
    }
}