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

        public int Extract(string CorrelationID)
        {
            try
            {
                throw new NotImplementedException();
               // return 1;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public int TransformData(string CorrelationID)
        {
            try
            {
                throw new NotImplementedException();
              //  return 1;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public int WriteData(string CorrelationID)
        {
            try
            {
                throw new NotImplementedException();
               // return 1;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }
        //public bool SendWarningEmail(string CorrelationID)
        //{
        //    try
        //    {
        //        var messages = new List<CustomEmailWarningMessageModel>();

        //        var warningEmailList = new CustomEmailWarningMessageModel()
        //        {
        //            ID = "1",
        //            Level = "Warning",
        //            Message = "This is a warning message",
        //            WhatToDo = "Please fix the issue"
        //        };

        //        messages.Add(warningEmailList);

        //        _emailService.SendCustomListAsync(messages);
        //        return true;
        //    }
        //    catch (System.Exception ex)
        //    {
        //        _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
        //        throw;
        //    }
        public async Task<List<CustomEmailWarningMessageModel>> WriteDataAsync(string CorrelationID)
        {
            try
            {

                var messages = new List<CustomEmailWarningMessageModel>();
                var srcimportServiceModels = await _washuBadgeDataService.TransferDataDestinationDbAsync();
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

        public async Task<List<CustomEmailWarningMessageModel>> loadDataAsync(string CorrelationID)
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
        public bool SendWarningEmail(string CorrelationID)
        {
            try
            {
                if (_errorobjects?.Count > 0)
                    _emailService.SendCustomListAsync(_errorobjects);
                return true;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public bool SendWarningEmail(string CorrelationID, List<CustomEmailWarningMessageModel> messages)
        {
            // no messages, no send...
            if (messages?.Count == 0) return false;
            try
            {
                _emailService.SendCustomListAsync(messages);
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