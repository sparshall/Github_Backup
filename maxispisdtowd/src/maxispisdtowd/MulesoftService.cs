using EA.Mulesoft;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using maxispisdtowd.Data;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using maxispisdtowd.Options;

namespace maxispisdtowd
{
    public interface IMulesoftService
    {
        Task<int> GetAllWorkersAsync(List<string> wWUPeopleIds);
        string CorrelationId { set; }
    }
    public class MulesoftService: IMulesoftService
    {
        private readonly IntDBContext _iintdb;
        private readonly IWorkerProvider _workerProvider;
        private readonly ILogger<MulesoftService> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private string correlationId;

        public MulesoftService(IWorkerProvider workerProvider, IntDBContext iintdb, ILogger<MulesoftService> logger, DRATaskOptions draTaskOptions)
        {
            _workerProvider = workerProvider;
            _iintdb = iintdb;
            _logger = logger;
            _draTaskOptions = draTaskOptions;
        }

        public string CorrelationId
        {
            get { return correlationId; }
            set
            {
                correlationId = value;
                _workerProvider.SetCorrelationId(value);
            }
        }

        #region [ ==== Worker Logic =======]
        /// <summary>
        /// This method is to Get all the Worker related data from mulesoft end point with Delta from and Delta to (i.e, only last 5 days of data from current run date) based on the last run date on the history table
        /// and store it onto the destination database i.e, [wdhrsistoarchperslDestination_Dev].  
        /// </summary>
        public async Task<int> GetAllWorkersAsync(List<string> wWUPeopleIds)
        {
            var DRAId = _draTaskOptions.TaskID;

            try
            {
                var emptyWorkers = new List<Worker>();
                var options = new WorkerRequestOptions
                {
                    IDs = wWUPeopleIds
                };

                var responseValue = await _workerProvider.GetWorkersAsync(options, _iintdb);

                return responseValue;
            }

            catch (Exception ex)
            {
                var message = ex.ToString();
                _logger.LogError($"{DRAId}, { correlationId }, Error while calling GetAllWorkersAsync " + message);
                throw new Exception($"{DRAId}, { correlationId }, Error while calling GetAllWorkersAsync " + message);
            }

        }
        #endregion
    }
}
