using cardprodqueuetosisbmtable.Models;
using cardprodqueuetosisbmtable.Options;
using EA.Email;
using EA.FileIO;
using Microsoft.Extensions.Options;

namespace cardprodqueuetosisbmtable.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly DRAFileIOOptions _dRAFileIOOptions;
        private readonly ICustomEmailObjects<CustomEmailWarningMessageModel> _emailService;
        private readonly IManageQueue _manageQueue;
        private readonly IBadgeMasterReplicationService _badgeMasterReplicationService;

        private List<CustomEmailWarningMessageModel> _errorobjects = new();


        //private readonly IFileOutput<FileOutputModel> _fileOutput;

        public ProcessData(ILogger<ProcessData> logger,
            IOptions<DRATaskOptions> dRATaskOptions,
            IOptions<DRAFileIOOptions> draFileIOOptions,
            ICustomEmailObjects<CustomEmailWarningMessageModel> emailService,
            IManageQueue manageQueue,
            IBadgeMasterReplicationService badgeMasterReplicationService
            )
        {
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;
            _dRAFileIOOptions = draFileIOOptions.Value;
            _emailService = emailService;
            _manageQueue = manageQueue;
            _badgeMasterReplicationService = badgeMasterReplicationService;

        }

        public async Task<int> ExtractAsync(string CorrelationID)
        {
            int ObjectCount = 0;
            _errorobjects = new List<CustomEmailWarningMessageModel>();

            try
            {
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Extract Queue Processing Beginning");

                while ( _manageQueue.UpdateObjectsCount(CorrelationID) > 0) 
                {
                    _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Extract Queue Processing Beginning: Queue ObjectCount = {_manageQueue.UpdateObjectsCount(CorrelationID)}");
                    var qobjects = _manageQueue.LoadObjects(CorrelationID);

                    foreach (var qobj in qobjects)
                    {
                        ObjectCount++;

                        try
                        {
                            await _badgeMasterReplicationService.ReplicateBadgeMasterAsync(qobj.CardId);
                        }
                        catch (Exception e)
                        {
                            _errorobjects.Add(new CustomEmailWarningMessageModel()
                            {
                                CardId = qobj.CardId,
                                Message = e.ToString(),
                                WhatToDo = "Resolve Exception"
                            });
                            throw;
                        }
                        finally
                        {
                            _manageQueue.ProcessObject(CorrelationID, qobj);
                        }
                    }
                }

                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Extract Queue Processing Beginning: Queue ObjectCount = {_manageQueue.UpdateObjectsCount(CorrelationID)}");

                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Extract Queue Processing Beginning: Queue Processed Count = {ObjectCount}");
                _logger.LogInformation($"{_draTaskOptions.TaskID}, {CorrelationID}, Extract Queue Processing Beginning");

                return ObjectCount;

            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }

        public async Task<bool> SendWarningEmailAsync(string CorrelationID)
        {
            try
            {
                if ( _errorobjects?.Count > 0 )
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