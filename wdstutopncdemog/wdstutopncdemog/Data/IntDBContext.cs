using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using EA.Mulesoft.Models.Domain;
using wdstutopncdemog.Models;

namespace wdstutopncdemog.Data
{
    public interface IIntDbContext 
    {
        public int ExecuteSqlRaw(string sql, string scriptName);
        public void AddLastRunDate(string correlationId, string endpointName, DateTime lastRunDateTime);
    }

    public class IntDbContext : DbContext, IIntDbContext
	{
		#region api

        #region delivered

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

        public EndpointRunDate GetLastRunDateTime(string endpointName)
        {
            var returnValue = EndpointRunDates
                .Where(h => string.Equals(h.EndpointName, endpointName))
                .OrderByDescending(h => h.Id)
                .FirstOrDefault() ??
            // ======= If Null, Empty Run Date for Endpoint =======
                new EndpointRunDate
                {
                    EndpointName = endpointName
                };

            return returnValue;
        }

        public string GetParameter(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentNullException(nameof(key), "Cannot find parameter without key.");
            }

            var param = Parameters
                            .Where(p => string.Equals(p.Key, key))?
                            .Select(p => p.Value)?
                            .First();

            if (param == null || string.IsNullOrEmpty(param.ToString()))
            {
                throw new InvalidOperationException("This application cannot be executed without required runtime parameters.");
            }

            return param;
        }

        public T GetParameter<T>(string key)
        {
            var param = GetParameter(key);

            var converter = TypeDescriptor.GetConverter(typeof(T));
            if (converter.IsValid(param))
            {
                var returnValue = (T)converter.ConvertFrom(param);

                return returnValue;
            }
            return default;
        }

        #endregion delivered

        public int ExecuteSqlRaw(string sql, string scriptName)
        {
            try
            {
                return Database.ExecuteSqlRaw(sql);
            }
            catch (Exception ex)
            {
                throw new Exception(scriptName, ex);
            }
        }
        
        public void TruncateTable<T>() where T : class
		{
			try
			{
				var tableName = Model.FindEntityType(typeof(T))!.GetTableName();
				Database.ExecuteSqlRaw($"TRUNCATE TABLE [{tableName}]");
			}
			catch (Exception ex)
			{
				throw new($"{nameof(TruncateTable)}<{typeof(T).Name}>", ex);
			}
        }

		#endregion api

		#region construction

		public IntDbContext(DbContextOptions<IntDbContext> options)
            : base(options) { }

        public IntDbContext(DbContextOptions<IntDbContext> options, IConfiguration config)
            : base(options)
        {
            _config = config;
            var timeout = config.GetValue<int>("IntDbContextOptions:CommandTimeout");

            if (timeout > 0)
            {
                Database.SetCommandTimeout(timeout);
            }
        }

        private IConfiguration _config;

		#endregion construction

		#region dbSets

		public DbSet<EndpointRunDate> EndpointRunDates { get; set; }
        public DbSet<RuntimeParameter> Parameters { get; set; }
		public DbSet<StudentDemographicsRow> StudentDemographicsRows { get; set; }

        public DbSet<StudentV2> StudentsV2 { get; set; }
        public DbSet<WdPncFilteredStudent> WdPncFilteredStudents { get; set; }

        public DbSet<HousingAssignments> HousingAssignments { get; set; }
		public DbSet<AthleticTeamMembership> AthleticTeamMemberships { get; set; }
		public DbSet<AcademicPeriod> AcademicPeriods { get; set; }
		public DbSet<AcademicProgram> AcademicPrograms { get; set; }
		public DbSet<AcademicUnit> AcademicUnits { get; set; }
		public DbSet<StudentAthleticsRecord> StudentAthletics { get; set; }
		public DbSet<StudentFirstAttendenceRecord> StudentFirstAttendenceRecords { get; set; }
        public DbSet<StudentHousing> StudentHousingRecords { get; set; }
        public DbSet<StudentCreditHour> StudentCreditHours { get; set; }
		public DbSet<StudentAcademicStatusCode> StudentAcademicStatusCodes { get; set; }


		#endregion dbSets
	}
}