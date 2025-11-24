using EA.Mulesoft;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Workers;
using EA.Mulesoft.Providers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using wdhrstutoarchpersl.Data;


namespace wdhrstutoarchpersl
{
    public interface IMulesoftManager
    {
        Task<int> GetAllWorkersAsync();
        Task<int> GetAcademicAffiliatesAsync();

        Task<int> GetAllStudentsAsync();

        Task<int> GetStudentHousingAsync();




        string CorrelationId { set; }
    }
    public class MulesoftManager : IMulesoftManager
    {
        private readonly DestDBContext _dbContext;
        private readonly IntDbContext _iintdb;
        private readonly IWorkerProvider _workerProvider;
        private readonly IAcademicAffiliateProvider _academicAffiliateProvider;
        private readonly IStudentProviderV2 _studentProviderV2;
        private readonly IAthleticTeamProvider _athleticTeamProvider;
        private readonly IAcademicSectionsProvider _academicSectionsProvider;
        private string? correlationId;

        public MulesoftManager(IWorkerProvider workerProvider, IntDbContext iintdb, DestDBContext dbContext,
            IAcademicAffiliateProvider academicAffiliateProvider, IStudentProviderV2 studentProviderV2, IAthleticTeamProvider athleticTeamProvider, IAcademicSectionsProvider academicSectionsProvider)
        {
            _workerProvider = workerProvider;
            _iintdb = iintdb;
            _dbContext = dbContext;
            _academicAffiliateProvider = academicAffiliateProvider;
            _studentProviderV2 = studentProviderV2;

        }

        public string? CorrelationId
        {
            get { return correlationId; }
            set
            {
                correlationId = value;
                _workerProvider.SetCorrelationId(value);
                _academicAffiliateProvider.SetCorrelationId(value);
                _studentProviderV2.SetCorrelationId(value);

            }
        }

        #region [ ==== Worker Logic =======]
        /// <summary>
        /// This method is to Get all the Worker related data from mulesoft end point with Delta from and Delta to (i.e, only last 5 days of data from current run date) based on the last run date on the history table
        /// and store it onto the destination database i.e, [wdhrstutoarchperslDestination_Dev].  
        /// </summary>
        public async Task<int> GetAllWorkersAsync()
        {
            var emptyWorkers = new List<Worker>();
            var lastRun = _iintdb.GetLastRunDateTime(nameof(GetAllWorkersAsync));
            var options = new WorkerRequestOptions
            {
                Sections = new List<SectionType>
                {
                    SectionType.Personal,
                    SectionType.Employment,
                    SectionType.Organizations
                },               
                UseBulkEndPoint = true,
                DeltaFrom = lastRun.LastRunDateTime,
                IncludeTerminationData = true,
                DeltaTo = DateTimeOffset.UtcNow,

                Count = 250,
                Page = 1
            };

            var responseValue = await _workerProvider.GetWorkersAsync(options, _dbContext);

            return responseValue;
        }
        #endregion

        #region [ ==== Academic Affiliates Logic =======]
        /// <summary>
        /// This method is to Get the Academic Affiliates Data from Mulesoft end point and store it onto the destination database i.e, [wdhrstutoarchperslDestination_Dev].  
        /// </summary>
        public async Task<int> GetAcademicAffiliatesAsync()
        {
            var responseValue = await _academicAffiliateProvider.GetAcademicAffiliatesAsync(_dbContext);

            return responseValue;
        }
        #endregion

        #region [ ==== Students Logic =======]
        /// <summary>
        /// This method is to Get the Students Data from Mulesoft end point and store it onto the destination database i.e, [wdhrstutoarchperslDestination_Dev].  
        /// </summary>
        public async Task<int> GetAllStudentsAsync()
        {
            var emptyStudents = new List<StudentV2>();           
            var lastRun = _iintdb.GetLastRunDateTime(nameof(GetAllStudentsAsync));
            var options = new StudentRequestOptionsV2
            {
                Count = 100,
                Page = 1,
              //  IncludeSimpleStudentData = true
            };

            var responseValue = await _studentProviderV2.GetStudentsAsync(options, _dbContext);

            return responseValue;
        }
        #endregion
        #region [ ==== Students Housing Logic =======]
        public async Task<int> GetStudentHousingAsync()
        {
            var emptyHousing = new List<HousingAssignments>();
              var lastRun = _iintdb.GetLastRunDateTime(nameof(GetStudentHousingAsync));
            var options = new StudentHousingRequestOptions
            {
                Count = 100,
                Page = 1,
                //  IncludeSimpleStudentData = true
            };

            var responseValue = await _studentProviderV2.GetStudentHousingAsync(options, _dbContext);

            return responseValue;
        }
        #endregion
        #region [ ==== Athelitic Team Logic =======]
       
        #endregion
        #region [ ==== Academic Section Logic =======]
        
        #endregion

    }

}