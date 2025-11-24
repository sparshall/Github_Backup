using EA.Mulesoft;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Locations;
using EA.Mulesoft.Models.Domain.Workers;
using EA.Mulesoft.Models.Domain.StudentsV2;
using EA.Mulesoft.Providers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using wdstutot2flexdan.Data;


namespace wdstutot2flexdan
{
    public interface IMulesoftManager
    {
        Task<int> GetAllWorkersAsync();
        

        Task<int> GetAllStudentsAsync();

        Task<int> GetStudentHousingAsync();

        Task<int> GetAllBuildingsAsync();


        string CorrelationId { set; }
    }
    public class MulesoftManager : IMulesoftManager
    {
        private readonly IntDbContext _intDbContext;
        private readonly IWorkerProvider _workerProvider;        
        private readonly IStudentProviderV2 _studentProviderV2; 
        private readonly ILocationProvider _locationProvider;
        private string? correlationId;

        public MulesoftManager(IWorkerProvider workerProvider, IntDbContext intDbContext, 
            IStudentProviderV2 studentProviderV2, ILocationProvider locationProvider)
        {
            _workerProvider = workerProvider;
            _intDbContext = intDbContext;           
            _studentProviderV2 = studentProviderV2;
            _locationProvider = locationProvider;

        }

        public string? CorrelationId
        {
            get { return correlationId; }
            set
            {
                correlationId = value;
                _workerProvider.SetCorrelationId(value);               
                _studentProviderV2.SetCorrelationId(value);
                _locationProvider.SetCorrelationId(value);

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
            var lastRun = _intDbContext.GetLastRunDateTime(nameof(GetAllWorkersAsync));
            var options = new WorkerRequestOptions
            {
                Sections = new List<SectionType>
                {
                    SectionType.Personal,
                    SectionType.Employment,
                    SectionType.Organizations
                },
                Status = WorkerStatus.Active,
                UseBulkEndPoint = true,
                DeltaFrom = lastRun.LastRunDateTime,
                DeltaTo = DateTimeOffset.UtcNow,
                Count = 100,
                Page = 1
            };

            var responseValue = await _workerProvider.GetWorkersAsync(options, _intDbContext);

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
            var lastRun = _intDbContext.GetLastRunDateTime(nameof(GetAllStudentsAsync));
            var options = new StudentRequestOptionsV2
            {
                Count = 100,
                Page = 1,
              //  IncludeSimpleStudentData = true
            };

            var responseValue = await _studentProviderV2.GetStudentsAsync(options, _intDbContext);

            return responseValue;
        }
        #endregion
        #region [ ==== Students Housing Logic =======]
        public async Task<int> GetStudentHousingAsync()
        {
            var emptyHousing = new List<HousingAssignments>();
              var lastRun = _intDbContext.GetLastRunDateTime(nameof(GetStudentHousingAsync));
            var options = new StudentHousingRequestOptions
            {
                Count = 100,
                Page = 1,
                //  IncludeSimpleStudentData = true
            };

            var responseValue = await _studentProviderV2.GetStudentHousingAsync(options, _intDbContext);

            return responseValue;
        }
        #endregion
        #region [ ==== Building Logic =======]
        public async Task<int> GetAllBuildingsAsync()
        {
            var emptyBuilding= new List<Building>();
            var lastRun = _intDbContext.GetLastRunDateTime(nameof(GetAllBuildingsAsync));
            var options = new BuildingRequestOptions
            {
                BuildingStatus = "Active",
                //  IncludeSimpleStudentData = true
            };

            var responseValue = await _locationProvider.GetBuildingsAsync(options, _intDbContext);

            return responseValue;
        }
        #endregion



    }

}