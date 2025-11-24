using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.CustomExceptions;
using EA.Mulesoft.Models.Domain;
using EA.Mulesoft.Models.Domain.Workers;
using Microsoft.EntityFrameworkCore;

namespace EA.Mulesoft
{
    public interface IWorkerProvider : IBaseProvider
    {
        Task<IList<WorkerIdListItem>> GetWorkerIdsAsync(WorkerIdsRequestOptions options);

        [Obsolete("This method is deprecated. Use GetWorkersAsync(WorkerRequestOptions, DbContext) instead.")]
        Task<WorkersResponse> GetWorkersAsync(WorkerRequestOptions options);

        Task<int> GetWorkersAsync(WorkerRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema=true);
        Task<int> GetFutureWorkersAsync(WorkerRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema=true);

    }

    public class WorkerProvider : BaseProvider, IWorkerProvider
    {
        private readonly IWorkerService _workerService;
        private readonly IWorkerOptionsValidator _workerOptionsValidator;

        public WorkerProvider(IWorkerService workerService, IWorkerOptionsValidator workerOptionsValidator, ICorrelationIdManager correlationIdManager)
            : base(correlationIdManager)
        {
            _workerService = workerService;
            _workerOptionsValidator = workerOptionsValidator;
        }

        public async Task<IList<WorkerIdListItem>> GetWorkerIdsAsync(WorkerIdsRequestOptions options)
        {
            return await _workerService.GetWorkerIdsAsync(options);
        }

        [Obsolete("This method is deprecated. Use GetWorkersAsync(WorkerRequestOptions, DbContext) instead.")]
        public async Task<WorkersResponse> GetWorkersAsync(WorkerRequestOptions options)
        {
            var errors = _workerOptionsValidator.ValidateWorkerRequestOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            return await _workerService.GetWorkersAsync(options);
        }

        public async Task<int> GetWorkersAsync(WorkerRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema=true)
        {
            var errors = _workerOptionsValidator.ValidateWorkerRequestOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _workerService.GetWorkersAsync(options, dbContext, callback, resetSchema);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }

        public async Task<int> GetFutureWorkersAsync(WorkerRequestOptions options, DbContext dbContext, Action callback = null, bool resetSchema = true)
        {
            options.UseBulkEndPoint = false;
            options.UseFutureHireDate = true;

            var errors = _workerOptionsValidator.ValidateWorkerRequestOptions(options);
            if (errors.Any())
            {
                throw new MulesoftValidationException($"{OPTIONS_INVALID} {string.Join(' ', errors)}");
            }

            var result = await _workerService.GetFutureWorkersAsync(options, dbContext, callback, resetSchema);
            if (result <= 0)
            {
                // Send different response/exception?
            }
            return result;
        }
    }
}
