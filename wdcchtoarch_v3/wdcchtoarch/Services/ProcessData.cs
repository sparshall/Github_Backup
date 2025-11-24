using wdcchtoarch.Models;
using wdcchtoarch.Options;
using EA.Email;
using EA.FileIO;
using Microsoft.Extensions.Options;

namespace wdcchtoarch.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly ICustomEmailObjects<CustomEmailWarningMessageModel> _emailService;
        private readonly IMulesoftManager _mulesoftManager;

        //private readonly IFileOutput<FileOutputModel> _fileOutput;

        public ProcessData(ILogger<ProcessData> logger,
                IOptions<DRATaskOptions> dRATaskOptions,
                IOptions<DRAFileIOOptions> draFileIOOptions,
            ICustomEmailObjects<CustomEmailWarningMessageModel> emailService,
            IMulesoftManager mulesoftManager
            //IFileOutput<FileOutputModel> fileOutput,       
            )
        {
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;
            _dRAFileIOOptions = draFileIOOptions.Value;
            _emailService = emailService;
            _mulesoftManager = mulesoftManager;
            //_fileOutput = fileOutput;   
        }

        public int Extract(string CorrelationID)
        {
            try
            { 
                _mulesoftManager.CorrelationId = CorrelationID;

                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Begin work");

                var organization = _mulesoftManager.GetAllCostCenterHierarchyAsync().GetAwaiter().GetResult();

                if (organization < 0)
                {
                    _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, Error While getting organization.");
                    throw new Exception("Error While getting CostCenter, So DRA work failed");
                }
                return 1;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");

                var es = ex?.ToString();
                var ein = ex?.InnerException?.ToString() ?? "";

                if (es == null) es = "";

                var errorMessage = "Exception: " + es + "InnerException: " + ein;

                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {errorMessage}, {es}, {ein}");
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, Task: Exit task");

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