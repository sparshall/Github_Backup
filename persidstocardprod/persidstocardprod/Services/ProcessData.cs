using persidstocardprod.Models;
using persidstocardprod.Options;
using EA.Email;
using EA.FileIO;
using Microsoft.Extensions.Options;
using EA.Email.Extensions;

namespace persidstocardprod.Services
{
    public class ProcessData : IProcessData
    {
        private readonly ILogger<ProcessData> _logger;
        private readonly DRATaskOptions _draTaskOptions;
        private readonly ICustomEmailObjects<CustomEmailWarningMessageModel> _emailService;
        private readonly IIdaUidNameService _idaUidNameService;
        private readonly IIdaUidSsnService _idaUidSsnService;
        private readonly IIdtWorkdayWorkerCoreStageService _idtWorkdayWorkerCoreStageService;
        private readonly IPersonAttributesService _personAttributesService;
        private readonly IPersonIdsService _personIdsService;
        private readonly IWupeopleidXrefService _wupeopleidXrefService;
        private readonly IIdaEliotFormattedNameService _idaEliotFormattedNameService;

        public ProcessData(ILogger<ProcessData> logger,
                IOptions<DRATaskOptions> dRATaskOptions,
                ICustomEmailObjects<CustomEmailWarningMessageModel> emailService,
                IIdaUidNameService idaUidNameService,
                IIdaUidSsnService idaUidSsnService,
                IIdtWorkdayWorkerCoreStageService idtWorkdayWorkerCoreStageService,
                IPersonAttributesService personAttributesService,
                IPersonIdsService personIdsService,
                IWupeopleidXrefService wupeopleidXrefService,
                IIdaEliotFormattedNameService idaEliotFormattedNameService
            )
        {
            _logger = logger;
            _draTaskOptions = dRATaskOptions.Value;
            _emailService = emailService;
            _idaUidNameService = idaUidNameService;
            _idaUidSsnService = idaUidSsnService;
            _idtWorkdayWorkerCoreStageService = idtWorkdayWorkerCoreStageService;
            _personAttributesService = personAttributesService;
            _personIdsService = personIdsService;
            _wupeopleidXrefService = wupeopleidXrefService;
            _idaEliotFormattedNameService = idaEliotFormattedNameService;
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

        public List<CustomEmailWarningMessageModel> WriteData(string CorrelationID)
        {
            try
            {
                var messages = new List<CustomEmailWarningMessageModel>();

                // these may be executed in parallel
                var wupeopleidXrefServiceTask = _wupeopleidXrefService.ReplicateWupeopleidXrefAsync();
                var idaUidNameServiceTask = _idaUidNameService.ReplicateIdaUidNameAsync();
                var idaUidSsnServiceTask = _idaUidSsnService.ReplicateIdaUidSsnAsync();
                var idtWorkdayWorkerCoreStageServiceTask = _idtWorkdayWorkerCoreStageService.ReplicateIdtWorkdayWorkerCoreStageAsync();
                var personIdsServiceTask = _personIdsService.ReplicatePersonIdsAsync();
                var personAttributesServiceTask = _personAttributesService.ReplicatePersonAttributesAsync();
                var eliotFormattedNameServiceTask = _idaEliotFormattedNameService.ReplicateIdaEliotFormattedNameAsync();
                Task.WaitAll(
                    wupeopleidXrefServiceTask,
                    idaUidNameServiceTask,
                    idaUidSsnServiceTask,
                    idtWorkdayWorkerCoreStageServiceTask,
                    personIdsServiceTask,
                    personAttributesServiceTask,
                    eliotFormattedNameServiceTask
                    );

                // collect the results
                messages.AddRange(wupeopleidXrefServiceTask.Result);
                messages.AddRange(idaUidNameServiceTask.Result);
                messages.AddRange(idaUidSsnServiceTask.Result);
                messages.AddRange(idtWorkdayWorkerCoreStageServiceTask.Result);
                messages.AddRange(personIdsServiceTask.Result);
                messages.AddRange(personAttributesServiceTask.Result);
                messages.AddRange(eliotFormattedNameServiceTask.Result);

                return messages;
            }
            catch (System.Exception ex)
            {
                _logger.LogError($"{_draTaskOptions.TaskID}, {CorrelationID}, {ex.Message}");
                throw;
            }
        }
    }
}