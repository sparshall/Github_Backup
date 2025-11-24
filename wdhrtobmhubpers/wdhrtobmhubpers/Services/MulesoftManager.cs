
using EA.Mulesoft.Models.Domain.Workers;
using EA.Mulesoft.Models;
using EA.Mulesoft;
using wdhrtobmhubpers.Data;
using Microsoft.Extensions.Options;
using wdhrtobmhubpers.Options;

namespace wdhrtobmhubpers.Services
{
    public class MulesoftManager : IMulesoftManager
    {
        private readonly IWorkerProvider _workerProvider;
        private readonly IntDbContext _intDbContext;
        private readonly MulesoftManagerOptions _mulesoftManagerOptions;

        /// <summary>
        /// constructor for injection
        /// </summary>
        /// <param name="workerProvider">EA.Mulesoft IWorkerProvider</param>
        /// <param name="intDbContext">integration database context</param>
        public MulesoftManager(
            IWorkerProvider workerProvider, 
            IntDbContext intDbContext,
            IOptions<MulesoftManagerOptions> mulesoftManagerOptions)
        {
            _workerProvider = workerProvider;
            _intDbContext = intDbContext;
            _mulesoftManagerOptions = mulesoftManagerOptions.Value;
        }

        /// <summary>
        /// This method is to Get all the Worker related data from mulesoft end point with 
        /// Delta from and Delta to (i.e, only last 5 days of data from current run date) based on the last run date on the history table
        /// and store it onto the destination database  
        /// </summary>
        public async Task<int> GetAllWorkersAsync(
            string correlationId)
        {
           // correlation id is required
            if (string.IsNullOrEmpty(correlationId)) 
                throw new ArgumentNullException(nameof(correlationId));

            // construct request options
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
                Count = _mulesoftManagerOptions.WorkerRequestBatchSize,
                Page = 1
            };

            // retrieve and return count
            _workerProvider.SetCorrelationId(correlationId);
            var responseValue = await _workerProvider.GetWorkersAsync(options, _intDbContext);
            if (responseValue < 0)
                throw new Exception($"{correlationId}, [dra].MuleSoftManager.GetAllWorkersAsync says 'EA.Mulesoft.WorkerProvider failed (returned {responseValue})'");
            return responseValue;
        }
    }
}
