using scottparshallmoziptofile.Models;
using scottparshallmoziptofile.Options;
using EA.Email;
using EA.FileIO;
using Microsoft.Extensions.Options;

namespace scottparshallmoziptofile.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly ICustomEmailObjects<CustomEmailWarningMessageModel> _emailService;
        //private readonly IFileOutput<FileOutputModel> _fileOutput;

        public ProcessData(ILogger<ProcessData> logger,
                IOptions<DRATaskOptions> dRATaskOptions,
                IOptions<DRAFileIOOptions> draFileIOOptions,
            ICustomEmailObjects<CustomEmailWarningMessageModel> emailService
            //IFileOutput<FileOutputModel> fileOutput,       
            )
        {
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;
            _dRAFileIOOptions = draFileIOOptions.Value;
            _emailService = emailService;
            //_fileOutput = fileOutput;   
        }

        public int Extract(string CorrelationID)
        {
            try
            {
                throw new NotImplementedException();
                return 1;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public bool SendWarningEmail(string CorrelationID)
        {
            try
            {
                var messages = new List<CustomEmailWarningMessageModel>();

                var warningEmailList = new CustomEmailWarningMessageModel() 
                    {   ID = "1", 
                        Level="Warning" , 
                        Message="This is a warning message",
                        WhatToDo="Please fix the issue"
                    };

                messages.Add(warningEmailList);

                _emailService.SendCustomListAsync(messages);
                return true;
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
                return 1;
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
                return 1;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }
    }
}