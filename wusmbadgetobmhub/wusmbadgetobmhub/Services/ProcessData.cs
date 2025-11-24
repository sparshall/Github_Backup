using wusmbadgetobmhub.Models;
using wusmbadgetobmhub.Options;
using Microsoft.Extensions.Options;

namespace wusmbadgetobmhub.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions; 
       
        private readonly IWashuBadgeDataService _washuBadgeDataService;
 

        public ProcessData(ILogger<ProcessData> logger,
                IOptions<DRATaskOptions> dRATaskOptions,               
           
            IWashuBadgeDataService washuBadgeDataService
            
            )
        {
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;            
          
            _washuBadgeDataService = washuBadgeDataService;
           
        }


        public async Task<int> ExtractDataAsync(string CorrelationID)
        {
            try
            {
                return await _washuBadgeDataService.TransferDataIntoIntDbAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }



        public async Task<int> WriteDataAsync(string CorrelationID)
        {
            try
            {
                return await _washuBadgeDataService.TransferDataIntoBadgeMasterDbAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

    }
    
}