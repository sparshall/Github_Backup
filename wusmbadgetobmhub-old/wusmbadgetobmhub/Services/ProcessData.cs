using wusmbadgetobmhub.Models;
using wusmbadgetobmhub.Options;
using EA.Email;
using Microsoft.Extensions.Options;

namespace wusmbadgetobmhub.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions;       
        private readonly ICustomEmailObjects<CustomEmailWarningMessageModel> _emailService;
        private readonly IWashuBadgeDataService _washuBadgeDataService;
        private readonly List<CustomEmailWarningMessageModel> _errorobjects = new();
        //private readonly IFileOutput<FileOutputModel> _fileOutput;

        public ProcessData(ILogger<ProcessData> logger,
                IOptions<DRATaskOptions> dRATaskOptions,               
            ICustomEmailObjects<CustomEmailWarningMessageModel> emailService,
            IWashuBadgeDataService washuBadgeDataService
            //IFileOutput<FileOutputModel> fileOutput,       
            )
        {
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;            
            _emailService = emailService;
            _washuBadgeDataService = washuBadgeDataService;
            //_fileOutput = fileOutput;   
        }



        public async Task<List<CustomEmailWarningMessageModel>> WriteDataAsync(string CorrelationID)
        {
            try
            {

                var messages = new List<CustomEmailWarningMessageModel>();
                var srcimportServiceModels = await _washuBadgeDataService.TransferDataBadgeMasterDbAsync();
                //   Task.Wait(fileimportServiceTask);
                messages.AddRange(srcimportServiceModels);

                return messages;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public async Task<List<CustomEmailWarningMessageModel>> LoadDataAsync(string CorrelationID)
        {
            try
            {

                var messages = new List<CustomEmailWarningMessageModel>();
                var srcimportServiceModels = await _washuBadgeDataService.TransferDataIntDbAsync();
                //   Task.Wait(fileimportServiceTask);
                messages.AddRange(srcimportServiceModels);

                return messages;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }        
    }
    
}