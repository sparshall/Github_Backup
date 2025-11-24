using cardprodprovtobmtable.Models;
using cardprodprovtobmtable.Options;
using EA.Email;
using Microsoft.Extensions.Options;
using BadgeMasterSourceContext = cardprodprovtobmtable.Data.BadgeMasterSourceContext;

namespace cardprodprovtobmtable.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger; 
        private readonly DRATaskOptions _draTaskOptions;
        private readonly ICustomEmailObjects<CustomEmailWarningMessageModel> _emailService;
        private readonly BadgeMasterSourceContext _badgeMasterSourceContext;

        private readonly List<CustomEmailWarningMessageModel> _errorobjects = new();


        //private readonly IFileOutput<FileOutputModel> _fileOutput;

        public ProcessData(ILogger<ProcessData> logger,               
               BadgeMasterSourceContext badgeMasterSourceContext,               
                 IOptions<DRATaskOptions> dRATaskOptions,
            ICustomEmailObjects<CustomEmailWarningMessageModel> emailService
            //IFileOutput<FileOutputModel> fileOutput,       
            )
        {
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;
            _emailService = emailService;
            _badgeMasterSourceContext = badgeMasterSourceContext;
           
        }


        /// <summary>
        /// execute stored procedures to provision badgemaster
        /// </summary>
        /// <param name="DRAId"></param>
        /// <param name="correlationId"></param>
        /// <returns></returns>
        public async Task LoadAsync(string DRAId, string correlationId)
        {
           // execute stored procedure provisioning bm create
            await executeStoredProcedurebmcreateAsync();
          
            // execute stored procedure provisioning bm apply
            await executeStoredProcedurebmapplyAsync();
          
            // execute store procedure provisioning bm backfill
            await executeStoredProcedurebmbackfillAsync();
           
            // execute stored procedure provisioning update card status
            await executeStoredProcedurebmupatecardstatusAsync();


            // stored procedure bm create
            async Task executeStoredProcedurebmcreateAsync()
            {
              
                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.LoadAsync(); Started processing provisioning transaction bm create.");
                await _badgeMasterSourceContext.ExecuteStoredProcedurebmcreateAsync();
                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.LoadAsync(); Completed provisioning transaction create.");
            }

            // stored procedure bm apply
            async Task executeStoredProcedurebmapplyAsync()
            {
             
                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.LoadAsync(); Started processing provisioning transaction bm apply.");
                await _badgeMasterSourceContext.ExecuteStoredProcedurebmapplyAsync();
                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.LoadAsync(); Completed provisioning transaction apply.");
            }

            //  stored procedure bm backfill
            async Task executeStoredProcedurebmbackfillAsync()
            {
                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.LoadAsync(); Started processing provisioning transaction bm backfill.");
                await _badgeMasterSourceContext.ExecuteStoredProcedurebmbackfillAsync();
                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.LoadAsync(); Completed provisioning transaction backfill.");
            }


            // stored procedure bm update card status
            async Task executeStoredProcedurebmupatecardstatusAsync()
            {
                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.LoadAsync(); Started processing provisioning update card status.");
                await _badgeMasterSourceContext.ExecuteStoredProcedurebmupatecardstatusAsync();
                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.LoadAsync(); Completed provisioning update card status.");
            }

        }

        public async Task<bool> SendWarningEmailAsync(string CorrelationID)
        {
            try
            {
                if (_errorobjects?.Count > 0)
                    await _emailService.SendCustomListAsync(_errorobjects);
                return true;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }


    }
        
}