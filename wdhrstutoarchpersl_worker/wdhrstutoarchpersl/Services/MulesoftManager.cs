using EA.Mulesoft;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Workers;
using EA.Mulesoft.Providers;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using wdhrstutoarchpersl.Data;
using wdhrstutoarchpersl.Options;



namespace wdhrstutoarchpersl.Services
{

    public class MulesoftManager : IMulesoftManager
    {
        private readonly DestDBContext _dbContext;
        private readonly IntDbContext _iintdb;
        private readonly IWorkerProvider _workerProvider;
        private readonly IAcademicAffiliateProvider _academicAffiliateProvider;
        private readonly IStudentProviderV2 _studentProviderV2;
        private readonly DRATaskOptions _dRATaskOptions;

        private int _dRAWorkerTaskCount;
        private int _dRAStudentTaskCount;
        private string? correlationId;

        public MulesoftManager(IWorkerProvider workerProvider,
            IntDbContext iintdb, 
            DestDBContext dbContext,
            IAcademicAffiliateProvider academicAffiliateProvider, 
            IStudentProviderV2 studentProviderV2,
             IOptions<DRATaskOptions> dRATaskOptions
            )
        {
            _workerProvider = workerProvider;
            _iintdb = iintdb;
            _dbContext = dbContext;
            _academicAffiliateProvider = academicAffiliateProvider;
            _studentProviderV2 = studentProviderV2;
            _dRATaskOptions = dRATaskOptions.Value;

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
               _dRAWorkerTaskCount = _dRATaskOptions.WorkerRequestBatchSize;
                _dRAStudentTaskCount= _dRATaskOptions.StudentRequestBatchSize;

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
              //  DeltaFrom = lastRun.LastRunDateTime,
                IncludeTerminationData = true,
              //  DeltaTo = DateTimeOffset.UtcNow,
                Count = _dRAWorkerTaskCount,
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
         
                Count = _dRAStudentTaskCount,
                Page = 1,
                //  IncludeSimpleStudentData = true
            };

            var responseValue = await _studentProviderV2.GetStudentsAsync(options, _dbContext);

            return responseValue;
        }
        #endregion
        #region [ ==== Students Housing Logic =======]

        #endregion
        #region [ ==== Athelitic Team Logic =======]

        #endregion
        #region [ ==== Academic Section Logic =======]

        #endregion

    }

}