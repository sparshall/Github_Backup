using EA.Atrium.Model.Person;
using EA.Atrium.Model.System;
using EA.Atrium.Services;
using EA.Atrium.Services.Person;
using EA.Atrium.Services.System;
using EA.Email;
using EA.Email.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Logging;
using sispeopletoatrium.Configuration;
using sispeopletoatrium.Data;
using sispeopletoatrium.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static EA.Atrium.Services.AtriumResult;

namespace sispeopletoatrium
{

    /// <summary>
    /// process data!
    /// </summary>
    public class ProcessData : IProcessData
    {

        #region CLASS

        /// <summary>
        /// actions to take
        /// </summary>
        public enum ActionToTake
        {
            Unknown,
            CreateNewStudent,
            UpdateChangedStudent,
            CreateNewWorker,
            UpdateChangedWorker,
            ChangeStudentToWorker,
            ChangeWorkerToStudent
        }

        /// <summary>
        /// construct with dependencies
        /// </summary>
        /// <param name="personService">atrium sisPerson service</param>
        public ProcessData(
            IntDBContext intDBContext,
            SisDBContext sisDBContext, 
            IAtriumSystemService systemService,
            IAtriumPersonService personService,
            ProcessDataConfiguration processDataConfiguration,
            ICustomEmailObjects<CustomEmailWarningMessageModel> emailService,
            ILogger<ProcessData> logger
            )
        {
            _intDBContext = intDBContext;
            _sisDBContext = sisDBContext;
            _atriumSystemService = systemService;
            _atriumPersonService = personService;
            _processDataConfiguration = processDataConfiguration;
            _emailService = emailService;
            _logger = logger;
        }


        /// <summary>
        /// integration DB context
        /// </summary>
        private readonly IntDBContext _intDBContext;


        /// <summary>
        /// sis DB context
        /// </summary>
        private readonly SisDBContext _sisDBContext;

        /// <summary>
        /// atrium system service
        /// </summary>
        private readonly IAtriumSystemService _atriumSystemService;

        /// <summary>
        /// atrium perosn service
        /// </summary>
        private readonly IAtriumPersonService _atriumPersonService;

        /// <summary>
        /// logger
        /// </summary>
        private readonly ILogger<ProcessData> _logger;

        /// <summary>
        /// our configuration
        /// </summary>
        private readonly ProcessDataConfiguration _processDataConfiguration;


        /// <summary>
        /// custom email objects
        /// </summary>
        private readonly ICustomEmailObjects<CustomEmailWarningMessageModel> _emailService;
        #endregion
        #region IProcessData

        /// <summary>
        /// extract worker and student data from SIS
        /// </summary>
        public async Task<int> ExtractAsync(string DRAId, string correlationId, DateTime startupDateTime)
        {
            _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.ExtractAsync(); Started extracting deltas from SIS.");
            try
            {
                await executeStoredProcedureToGenerateDeltaAsync();
                return await pageDeltaPopulationIntoWorkingSetAsync();
            }
            finally
            {
                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.ExtractAsync(); Completed extracting deltas from SIS.");
            }

            async Task executeStoredProcedureToGenerateDeltaAsync()
            {
                if (!_intDBContext.GetParameter<bool>("doExecuteStoredProcedureToGenerateDelta", "true")) return;

                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.ExtractAsync(); Executed stored procedure to generate delta.");
                await _sisDBContext.ExecuteStoredProcedureToGenerateDeltaAsync();
            }

            async Task<int> pageDeltaPopulationIntoWorkingSetAsync()
            {
                if (!_intDBContext.GetParameter<bool>("doPageDeltaPopulationIntoWorkingSet", "true")) return 0;

                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.ExtractAsync(); paging delta population into working set.");

                await _intDBContext.TruncateWorkingSetAsync();

                int totalCount = 0;         // total people paged
                var lastWupid = -1;         // for paging by key
                var continuePaging = true;  // loop control
                while (continuePaging)      // true if last page query returned a full page of data
                {
                    // disposal will release tracking
                    using var intContextForPaging = _intDBContext.NewContext();

                    var pageCount = 0;
                    foreach(var delta in queryDeltaPopulationPage (lastWupid, _processDataConfiguration.SisDeltaPopulationPageSize))
                    {   // create, validate and add to the working set
                        var workingSet = new WorkingSet(delta);
                        if (workingSet.IsValid(ValidationSeverity.Information))
                            workingSet.ValidationStatus = WorkingSet.Statuses.Ready.ToString();
                        else
                        {
                            workingSet.ValidationStatus = WorkingSet.Statuses.Invalid.ToString();
                            workingSet.ValidationMessage = "$People validation error : {workingSet.ObjectIdentifier}; Messages: " + string.Join(",", workingSet.Errors.Select(t => t.Message));

                            // create audit if not valid
                            await intContextForPaging.WorkingAudit.AddAsync(
                                new WorkingAudit()
                                {
                                    WuPeopleId = workingSet.atmp_wupid,
                                    Timestamp = DateTime.Now,
                                    CorrelationID = correlationId,
                                    ValidationMessage = workingSet.ValidationMessage,
                                    ValidationStatus = workingSet.ValidationStatus,
                                    ActionsTaken = "None"
                                });
                        }
                        intContextForPaging.Add(workingSet);

                        lastWupid = delta.atmp_wupid;
                        pageCount++;
                    }
                    await intContextForPaging.SaveChangesAsync();

                    totalCount += pageCount;
                    continuePaging = pageCount >= _processDataConfiguration.SisDeltaPopulationPageSize;
                }
                return totalCount;
            }

            // page the delta population that is new or changed 
            IQueryable<SISPerson> queryDeltaPopulationPage(int lastWupid, int pageSize )
            {
                return _sisDBContext.AtriumPeopleDelta
                        .Where(p =>
                            (p.atmp_last_load_dt == null || p.atmp_last_load_dt < p.atmp_last_data_chg_dt)
                            && p.atmp_active == "Y"
                            && p.atmp_wupid > lastWupid)
                        .OrderBy(p => p.atmp_wupid)
                        .Take(pageSize)
                        .AsNoTracking();
            }
        }

        /// <summary>
        /// transform data to prepare it for loading
        /// </summary>
        public async Task<int> TransformAsync(string DRAId, string correlationId, DateTime startupDateTime)
        {
            try
            {
                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.TransformDataAsync(); Started transforming deltas in working set.");
                await Task.Run(() => {  /* NOTHING TO DO */ });
                return 0;
            }
            finally
            {
                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.TransformDataAsync(); Finished transforming deltas in working set.");
            }
        }

        public async Task<int> LoadAsync(string DRAId, string correlationId, DateTime startupDateTime)
        {
            try
            {
                // the last update timestamp to use for al updates
                var lastLoadDate = DateTime.Now;

                // retrieve demographics needed to configure
                await GetSystemDemographicsAsync();

                // log activity
                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.LoadAsync(); Starting loading transformed deltas from working set to atrium.");

                var totalCount = 0;         // total count loaded
                var lastWupid = -1;         // for paging by key
                var continuePaging = true;  // loop control
                while (continuePaging)      // true if last page query returned a full page of data
                {
                    // disposal will release tracking
                    using var intContextForPaging = _intDBContext.NewContext();

                    var pageCount = 0;
                    foreach (var workingSet in queryReadyWorkingSetPage(intContextForPaging, lastWupid, _processDataConfiguration.IntWorkingSetPageSize))
                    {
                        // create audit
                        var audit = new WorkingAudit()
                        {
                            WuPeopleId = workingSet.atmp_wupid,
                            Timestamp = DateTime.Now,
                            CorrelationID = correlationId
                        };
                        await intContextForPaging.WorkingAudit.AddAsync(audit);

                        try
                        {
                            (var status, var messages, var actionsTaken) = await ProcessDeltaAsync(workingSet, lastLoadDate, correlationId);
                            workingSet.atmp_last_load_dt = lastLoadDate;
                            workingSet.ValidationMessage = messages;
                            workingSet.ValidationStatus =
                                status switch
                                {   // partial if we were successful, but had messages
                                    true => string.IsNullOrEmpty (messages) switch { true => WorkingSet.Statuses.Processed.ToString(), false => WorkingSet.Statuses.Partial.ToString() },
                                    false => WorkingSet.Statuses.Failed.ToString()
                                    };
                            audit.ActionsTaken = actionsTaken;
                            audit.ValidationMessage = workingSet.ValidationMessage;
                            audit.ValidationStatus = workingSet.ValidationStatus;
                        }
                        catch (Exception e)
                        {
                            workingSet.ValidationMessage = $"ProcessData.ProcessDeltaAsync failed with exception: {e.ToString()}";
                            workingSet.ValidationStatus = WorkingSet.Statuses.Failed.ToString();
                            audit.ValidationMessage = workingSet.ValidationMessage;
                            audit.ValidationStatus = workingSet.ValidationStatus;
                            _logger.LogError(e,$"{DRAId}, {correlationId}, ProcessData.ProcessDeltaAsync failed");
                        }

                        lastWupid = workingSet.atmp_wupid;
                        pageCount++;
                    }
                    await intContextForPaging.SaveChangesAsync();
                    totalCount += pageCount;
                    continuePaging = pageCount >= _processDataConfiguration.IntWorkingSetPageSize;
                }

                return totalCount;
            }
            finally
            {
                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.LoadAsync(); Finished loading transformed deltas from working set to atrium");
            }

            // page the delta population that is ready to process (that passed validation)
            IQueryable<WorkingSet> queryReadyWorkingSetPage(IntDBContext _context, int lastWupid, int pageSize)
            {
                return _context.WorkingSet
                        .Where(w =>
                               w.ValidationStatus == "Ready"
                            && w.atmp_wupid > lastWupid)
                        .OrderBy(w => w.atmp_wupid)
                        .Take(pageSize);
            }

        }

        /// <summary>
        /// send warning email
        /// </summary>
        public async Task<bool> SendWarningEmailAsync(string DRAId, string correlationId, DateTime startupDateTime)
        {
            try
            {
                // log activity
                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.SendWarningEmailAsync(); Started sending emails for failures and warnings.");

                // messages to send
                var emailMessages = new List<CustomEmailWarningMessageModel>();

                var lastWupid = -1;         // for paging by key
                var continuePaging = true;  // loop control
                while (continuePaging)      // true if last page query returned a full page of data
                {
                    // disposal will release tracking
                    using var intContextForPaging = _intDBContext.NewContext();

                    var pageCount = 0;
                    foreach (var workingSet in queryFailedWorkingSetPage(intContextForPaging, lastWupid, _processDataConfiguration.IntWorkingSetPageSize))
                    {
                        var email = (Enum.Parse<WorkingSet.Statuses>(workingSet.ValidationStatus), workingSet.atmp_hasmanybadges) switch
                        {
                            (WorkingSet.Statuses.Partial or WorkingSet.Statuses.Failed or WorkingSet.Statuses.Invalid, _) =>
                                new CustomEmailWarningMessageModel()
                                {   // the ="..." escape sequence is so excel treats it as a text
                                    WuPeopleID = $"=\"{workingSet.atmp_wupid}\"",
                                    PersonName = $"{workingSet.atmp_lname}, {workingSet.atmp_fname}",
                                    EmployeeID = $"=\"{workingSet.atmp_emplid}\"",
                                    StudentID = $"=\"{workingSet.atmp_sisid}\"",
                                    Level = workingSet.ValidationStatus,
                                    Message = workingSet.ValidationMessage,
                                    WhatToDo = "Verify the source data for the Student in SIS, or for the Worker in Workday."
                                },
                            (_, "Y") =>
                                new CustomEmailWarningMessageModel()
                                {   // the ="..." escape sequence is so excel treats it as a text
                                    WuPeopleID = $"=\"{workingSet.atmp_wupid}\"",
                                    PersonName = $"{workingSet.atmp_lname}, {workingSet.atmp_fname}",
                                    EmployeeID = $"=\"{workingSet.atmp_emplid}\"",
                                    StudentID = $"=\"{workingSet.atmp_sisid}\"",
                                    Level = "Warning",
                                    Message = "This person has multiple identity cards.",
                                    WhatToDo = "Resolve multiple identity cards in source systems.",
                                    MultipleBadgeList = workingSet.atmp_hasmanybadgeslist
                                },
                            (_, _) =>
                                new CustomEmailWarningMessageModel()
                                {   // the ="..." escape sequence is so excel treats it as a text
                                    WuPeopleID = $"=\"{workingSet.atmp_wupid}\"",
                                    PersonName = $"{workingSet.atmp_lname}, {workingSet.atmp_fname}",
                                    EmployeeID = $"=\"{workingSet.atmp_emplid}\"",
                                    StudentID = $"=\"{workingSet.atmp_sisid}\"",
                                    Level = "Not Processed",
                                    Message = "This person was not processed.",
                                    WhatToDo = "Ask System Adminstrator to determine why the DRA did not process this person."
                                }
                        } ;
                        emailMessages.Add(email);

                        lastWupid = workingSet.atmp_wupid;
                        pageCount++;
                    }
                    continuePaging = pageCount >= _processDataConfiguration.IntWorkingSetPageSize;
                }

                // don't send email if it's going to be empty!
                if (!emailMessages.Any()) return false;

                // send it!
                await _emailService.SendCustomListAsync(emailMessages);
                return true;
            }
            finally
            {
                _logger.LogInformation($"{DRAId}, {correlationId}, ProcessData.SendWarningEmailAsync(); Finished sending emails for failures and warnings.");
            }

            // page the delta population that is ready to process (that passed validation)
            IQueryable<WorkingSet> queryFailedWorkingSetPage(IntDBContext _context, int lastWupid, int pageSize)
            {
                // return any working set that did not process, along with those folks with multiple cards
                return _context.WorkingSet
                        .Where(w =>
                            ( w.ValidationStatus != WorkingSet.Statuses.Processed.ToString()
                                || w.atmp_hasmanybadges == "Y"
                            )
                            && w.atmp_wupid > lastWupid)
                        .OrderBy(w => w.atmp_wupid)
                        .Take(pageSize);
            }
        }
        #endregion
        #region DELTA
        // process a delta
        private async Task<(bool, string, string)> ProcessDeltaAsync(WorkingSet delta, DateTime lastLoadDate, string correlationID)
        {
            _logger.LogInformation($"Processing {delta.atmp_wupid} from the working set.");

            var messages = new List<string>();

            // start with existing person in atrium, regardless of action to take
            (var atriumPerson, var wasFound) = await RetrieveOrCreatePersonAsync(delta.atmp_wupid);

            // because of the way atrium tags (dont) work, grab existing tags which must be removed later
            var existingTagIds = wasFound switch { false => new List<int>(), true => atriumPerson.Tags.Select(t => t.TagId).ToList() };

            // what are we to do
            (_, var tagsToRevoke, var accountsToAssign, var accountsToUpdate) = DetermineActionToTake(delta, wasFound) switch
            {
                ActionToTake.CreateNewStudent or ActionToTake.UpdateChangedStudent => ActOnNewOrChangedStudent(delta, atriumPerson),
                ActionToTake.CreateNewWorker or ActionToTake.UpdateChangedWorker => ActOnNewOrChangedWorker(delta, atriumPerson),
                ActionToTake.ChangeStudentToWorker => ActOnChangeStudentToWorker(delta, atriumPerson),
                ActionToTake.ChangeWorkerToStudent => ActOnChangeWorkerToStudent(delta, atriumPerson),
                _ => throw new Exception("Unable to determine the action to take")
            };

            // remove pre-existing tags
            atriumPerson.Tags.RemoveAll(t => existingTagIds.Contains(t.TagId));

            // create or update the person in atrium
            var actionsTaken = (wasFound ? "Updated Person" : "Created Person ");
            var personResult = wasFound switch
            {
                false =>await _atriumPersonService.CreatePersonAsync(atriumPerson),
                true => await _atriumPersonService.UpdatePersonAsync(atriumPerson)
            };
            var safeToContinue = addEmailWarning(personResult);

            // revoke tags that were removed from this person
            if (safeToContinue && tagsToRevoke.Any())
            {
                actionsTaken = $"{actionsTaken}; Revoked Tags";
                var revokeTagsResult = await _atriumPersonService.RevokeTagsAsync(atriumPerson.WuPeopleId, tagsToRevoke);
                safeToContinue = addEmailWarning(revokeTagsResult);
            }

            // assign requested accounts
            if (safeToContinue && accountsToAssign.Any())
            {
                actionsTaken = $"{actionsTaken}; Assigned Accounts";
                var assignResult = await _atriumPersonService.AssignAccountsAsync(atriumPerson.WuPeopleId, accountsToAssign);
                safeToContinue = addEmailWarning(assignResult);
            }

            // update requested accounts
            if (safeToContinue && accountsToUpdate.Any())
            {
                actionsTaken = $"{actionsTaken}; Updated Accounts";
                var assignResult = await _atriumPersonService.UpdateAccountsAsync(atriumPerson.WuPeopleId, accountsToUpdate);
                safeToContinue = addEmailWarning(assignResult);
            }

            // todo: add columns to delta for results
            // safeToContinue without messages is a success result
            // safeToContinue with messages is a partial result
            // !safeToContinue is an error result (will have messages)

            // update delta and commit
            if (safeToContinue) await updateDeltaWithStatusAsync();

            var returnMessage = string.Join(",", messages.Select(t => t));

            // finished with this delta
            return (safeToContinue, returnMessage, actionsTaken);

            bool addEmailWarning(AtriumResult atriumResult)
            {
                // add to email results
                messages.AddRange(atriumResult.Messages);

                // continue with the status
                return atriumResult.Status switch
                {
                    AtriumStatus.Success => true,
                    AtriumStatus.Partial => true,
                    _ => false
                };
            }

            async Task updateDeltaWithStatusAsync()
            {
                using var sisContextForUpdate = _sisDBContext.NewContext();
                var sisPerson = await sisContextForUpdate.FindAsync<SISPerson>(atriumPerson.WuPeopleId);
                if (sisPerson == null)
                    throw new Exception($"Unable to retrieve person from people table for update; wupeopleid = {atriumPerson.WuPeopleId}");

                sisPerson.atmp_last_load_dt = lastLoadDate;
                await sisContextForUpdate.SaveChangesAsync();
            }
        }

        /// <summary>
        /// retrieve existing person from atrium or create them if not found
        /// </summary>
        private async Task<(AtriumPerson, bool)> RetrieveOrCreatePersonAsync(int wupeopleId)
        {
            var atriumResult = 
                await _atriumPersonService.RetrievePersonAsync(
                    wupeopleId, 
                    new RetrievePersonFlags()
                    {
                        IncludePerson= true,
                        IncludeAccounts = true,
                        IncludeCards = true,
                        IncludeContactInfo = true,
                        IncludeDemographics = true,
                        IncludeLabels = true,
                        IncludeTags = true
                    } );
            return (atriumResult.IsSuccess, atriumResult.Result) switch
            {
                (true, not null) => (atriumResult.Result, true), // found
                (true, null) => (new AtriumPerson(wupeopleId), false), // not found
                (false, _) => throw new Exception($"Failed to retrieve person from atrium: {atriumResult.Messages[0]}")
            };
        }


        /// <summary>
        /// determine action to take
        /// </summary>
        /// <param name="sisPerson">SIS AtriumPerson to evaluate</param>
        /// <returns>action to take</returns>
        private ActionToTake DetermineActionToTake(WorkingSet workingSet, bool wasFound)
        {
            if (workingSet == null) throw new ArgumentNullException(nameof(workingSet));

            return (workingSet.atmp_atrium_flag.ToLower(), workingSet.atmp_primary_role.ToLower(), wasFound ) switch
            {
                ("new", "student", false) => ActionToTake.CreateNewStudent,
                ("new", "student", true ) => ActionToTake.UpdateChangedStudent,
                ("change", "student", false) => ActionToTake.CreateNewStudent,
                ("change", "student", true) => ActionToTake.UpdateChangedStudent,
                ("new", "faculty" or "staff", false) => ActionToTake.CreateNewWorker,
                ("new", "faculty" or "staff", true) => ActionToTake.UpdateChangedWorker,
                ("change", "faculty" or "staff", false) => ActionToTake.CreateNewWorker,
                ("change", "faculty" or "staff", true) => ActionToTake.UpdateChangedWorker,
                ("change to worker", _, _) => ActionToTake.ChangeStudentToWorker,
                ("change to student", _, _) => ActionToTake.ChangeWorkerToStudent,
                (_, _, _) => throw new Exception("DetermineActionTake() unable to determine action to take")
            };
        }

        /// <summary>
        /// act on a new workingSet
        /// </summary>
        /// <param name="workingSet"></param>
        /// <returns></returns>
        private (AtriumPerson, List<AtriumPersonTag>, List<AtriumPersonAccount>, List<AtriumPersonAccount>) ActOnNewOrChangedStudent(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            SetPersonInformation(workingSet, atriumPerson);
            SetStudentLabels(workingSet, atriumPerson);
            SetStudentDemographics(workingSet, atriumPerson);
            SetPersonCard(workingSet, atriumPerson);
            SetPersonEmail(workingSet, atriumPerson);
            var tagsToRevoke = SetStudentTags(workingSet, atriumPerson);
            (var accountsToAssign, var accountsToUpdate) = SetStudentAccounts(workingSet, atriumPerson);
            return (atriumPerson, tagsToRevoke, accountsToAssign, accountsToUpdate);

        }

        /// <summary>
        /// act on a new workingSet
        /// </summary>
        /// <param name="workingSet"></param>
        /// <returns></returns>
        private (AtriumPerson, List<AtriumPersonTag>, List<AtriumPersonAccount>, List<AtriumPersonAccount>) ActOnNewOrChangedWorker(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            SetPersonInformation(workingSet, atriumPerson);
            SetWorkerLabels(workingSet, atriumPerson);
            SetWorkerDemographics(workingSet, atriumPerson);
            SetPersonCard(workingSet, atriumPerson);
            SetPersonEmail(workingSet, atriumPerson);
            var tagsToRevoke = SetWorkerTags(workingSet, atriumPerson);
            (var accountsToAssign, var accountsToUpdate) = SetWorkerAccounts(workingSet, atriumPerson);
            return (atriumPerson, tagsToRevoke, accountsToAssign, accountsToUpdate);
        }

        /// <summary>
        /// act on changing a student to a worker
        /// </summary>
        /// <param name="workingSet"></param>
        /// <returns></returns>
        private (AtriumPerson, List<AtriumPersonTag>, List<AtriumPersonAccount>, List<AtriumPersonAccount>) ActOnChangeStudentToWorker(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            SetPersonInformation(workingSet, atriumPerson);

            ClearStudentLabels(workingSet, atriumPerson);
            SetWorkerLabels(workingSet, atriumPerson);

            ClearStudentDemographics(workingSet, atriumPerson);
            SetWorkerDemographics(workingSet, atriumPerson);

            SetPersonCard(workingSet, atriumPerson);
            SetPersonEmail(workingSet, atriumPerson);

            var tagsToRevoke = ClearStudentTags(workingSet, atriumPerson);
            SetWorkerTags(workingSet, atriumPerson);

            var accountsToUpdate = ClearStudentAccounts(workingSet, atriumPerson);
            (var accountsToAssign, _) = SetWorkerAccounts(workingSet, atriumPerson);

            return (atriumPerson, tagsToRevoke, accountsToAssign, accountsToUpdate);
        }

        /// <summary>
        /// act on changing a worker to a student
        /// </summary>
        /// <param name="workingSet"></param>
        /// <returns></returns>
        private (AtriumPerson, List<AtriumPersonTag>, List<AtriumPersonAccount>, List<AtriumPersonAccount>) ActOnChangeWorkerToStudent(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            SetPersonInformation(workingSet, atriumPerson);

            ClearWorkerLabels(workingSet, atriumPerson);
            SetStudentLabels(workingSet, atriumPerson);

            ClearWorkerDemographics(workingSet, atriumPerson);
            SetStudentDemographics(workingSet, atriumPerson);

            SetPersonCard(workingSet, atriumPerson);
            SetPersonEmail(workingSet, atriumPerson);

            var tagsToRevoke = ClearWorkerTags(workingSet, atriumPerson);
            SetStudentTags(workingSet, atriumPerson);

            var accountsToUpdate = ClearWorkerAccounts(workingSet, atriumPerson);
            (var accountsToAssign, _) = SetStudentAccounts(workingSet, atriumPerson);

            return (atriumPerson, tagsToRevoke, accountsToAssign, accountsToUpdate);
        }
        #endregion
        #region SYSTEM DEMOGRAPHICS

        /// <summary>
        /// get configured demographics
        /// </summary>
        /// <returns></returns>
        private async Task GetSystemDemographicsAsync()
        {
            var result = await _atriumSystemService.GetDemographicsAsync();
            if (!result.IsSuccess)
                throw new Exception($"Failed to retrieve demographics; IAtriumSystemService.GetDemographicsAsync returned: {result.Messages?[0]}");

            // we only need campus demographics
            _atriumCampusDemographic = result.Result.Where(d => d.DemographicId == _processDataConfiguration.CampusDemographicDemographicId).Single();
        }

        /// <summary>
        /// campus demographics configured in atrium
        /// </summary>
        private AtriumSystemDemographic _atriumCampusDemographic;

        /// <summary>
        /// find the option for a campus
        /// </summary>
        /// <param name="atmp_campus"></param>
        /// <returns></returns>
        private int? FindCampusDemographicOption(string atmp_campus)
        {
            return _atriumCampusDemographic.Options.Where(o => o.DemographicOptionName.Equals(atmp_campus?.Trim(), StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault()?.DemographicOptionId;
        }

        #endregion
        #region PERSON
        /// <summary>
        /// person information
        /// </summary>
        private void SetPersonInformation(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            atriumPerson.Information.FirstName = string.IsNullOrEmpty(workingSet.atmp_fname) ? "." : workingSet.atmp_fname;
            atriumPerson.Information.LastName = string.IsNullOrEmpty(workingSet.atmp_lname) ? "." : workingSet.atmp_lname;
            atriumPerson.Information.MiddleInit = (workingSet.atmp_middlename + " ").Substring(0, 1).Trim();
            atriumPerson.Information.PreferredName = workingSet.atmp_preferedname;
            atriumPerson.Information.Prefix = workingSet.atmp_titlename;
            atriumPerson.Information.Suffix = workingSet.atmp_suffixname;
            atriumPerson.Information.StatusId = workingSet.atmp_personstatus.Equals("Active", StringComparison.InvariantCultureIgnoreCase) switch
            {
                true => _processDataConfiguration.PersonActiveStatusId,
                false => _processDataConfiguration.PersonInactiveStatusId
            };
        }

        /// <summary>
        /// Identity Card
        /// </summary>
        private void SetPersonCard(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            SetCard(atriumPerson, _processDataConfiguration.MagstripeIdentityCardTypeId, workingSet.atmp_badgeid);
            SetCard(atriumPerson, _processDataConfiguration.EmailIdentityCardTypeId, workingSet.atmp_email_addr);
            SetCard(atriumPerson, _processDataConfiguration.WuPeopleIdCardTypeId, workingSet.atmp_wupid.ToString());
        }

        /// <summary>
        /// email address
        /// </summary>
        private void SetPersonEmail(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            SetEmail(atriumPerson, _processDataConfiguration.EmailTypeId, workingSet.atmp_email_addr);
        }
        #endregion
        #region STUDENT
        /// <summary>
        /// student labels
        /// </summary>
        /// <param name="workingSet"></param>
        /// <param name="atriumPerson"></param>
        private void SetStudentLabels(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            SetLabel(atriumPerson, _processDataConfiguration.StudentIdLabelId, workingSet.atmp_sisid);
        }

        /// <summary>
        /// clear student labels
        /// </summary>
        /// <param name="workingSet"></param>
        /// <param name="atriumPerson"></param>
        private void ClearStudentLabels(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            SetLabel(atriumPerson, _processDataConfiguration.StudentIdLabelId, null);
        }


        /// <summary>
        /// set demographics on a student
        /// </summary>
        /// <param name="workingSet"></param>
        /// <param name="atriumPerson"></param>
        private void SetStudentDemographics(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            SetDemographic(atriumPerson, _processDataConfiguration.PersonTypeDemographicId, _processDataConfiguration.PersonTypeStudentDemographicOptionId);
            SetDemographic(atriumPerson, _processDataConfiguration.CampusDemographicDemographicId, FindCampusDemographicOption(workingSet.atmp_campus));
        }

        private void ClearStudentDemographics(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            SetDemographic(atriumPerson, _processDataConfiguration.PersonTypeDemographicId, null);
            //            SetDemographic(atriumPerson, _processDataConfiguration.CampusDemographicDemographicId, null); // reset in SetWorkerDemographics
        }


        /// <summary>
        /// set tags for a student 
        /// </summary>
        /// <returns>
        ///  list of tags thust must be revoked to complete the update
        /// </returns>
        private List<AtriumPersonTag> SetStudentTags(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            var tagsToRevoke = new List<AtriumPersonTag>();
            if (SetTag(atriumPerson, _processDataConfiguration.ResidentAdvisorTagId, workingSet.atmp_s_resident_adv, out AtriumPersonTag atriumPersonTag))
                tagsToRevoke.Add(atriumPersonTag);
            if (SetTag(atriumPerson, _processDataConfiguration.GraduatingSeniorTagId, workingSet.atmp_s_gradsenior, out atriumPersonTag))
                tagsToRevoke.Add(atriumPersonTag);
            return tagsToRevoke;
        }

        /// <summary>
        /// set tags for a student 
        /// </summary>
        /// <returns>
        ///  list of tags thust must be revoked to complete the update
        /// </returns>
        private List<AtriumPersonTag> ClearStudentTags(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            var tagsToRevoke = new List<AtriumPersonTag>();
            if (SetTag(atriumPerson, _processDataConfiguration.ResidentAdvisorTagId, "N", out AtriumPersonTag atriumPersonTag))
                tagsToRevoke.Add(atriumPersonTag);
            if (SetTag(atriumPerson, _processDataConfiguration.GraduatingSeniorTagId, "N", out atriumPersonTag))
                tagsToRevoke.Add(atriumPersonTag);
            return tagsToRevoke;
        }


        /// <summary>
        /// set student accounts
        /// </summary>
        private (List<AtriumPersonAccount>, List<AtriumPersonAccount>) SetStudentAccounts(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            var accountsToAssign = new List<AtriumPersonAccount>();
            var accountsToUpdate = new List<AtriumPersonAccount>();
            setBearbucksAccount();
            setChargeToStudentAccount();
            return (accountsToAssign, accountsToUpdate);

            void setBearbucksAccount()
            {   // zero starting balance for bearbucks account
                if (SetAccount(atriumPerson, _processDataConfiguration.BearbucksAccountDefinitionId, 0, out AtriumPersonAccount atriumBearbucksAccount))
                    accountsToAssign.Add(atriumBearbucksAccount);
            }

            void setChargeToStudentAccount()
            {
                // charge to student account may be assigned, or it may be updated with the status set to active or inactive based on atmp_s_billstudent_allowed
                var isBillToStudentAllowed = workingSet.atmp_s_billstudent_allowed.Trim().Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                var atriumAccount = atriumPerson.Accounts.Where(a => a.AccountDefinitionId == _processDataConfiguration.BearbucksChargeToStudentAccountAccountDefinitionId).FirstOrDefault();
                var isActive = atriumAccount?.StatusId == _processDataConfiguration.AccountActiveStatusId;
                var _ = (isBillToStudentAllowed, atriumAccount, isActive) switch
                {
                    (true, not null, true) => /* do nothing */ atriumAccount,
                    (true, not null, false) => reactivateAccount(),
                    (true, null, _) => createAccount(),
                    (false, not null, true) => deactivateAccount(),
                    (false, not null, false) => /* do nothing */ atriumAccount,
                    (false, _, _) => /* do nothing */ atriumAccount
                };

                AtriumPersonAccount reactivateAccount()
                {
                    atriumAccount.StatusId = _processDataConfiguration.AccountActiveStatusId;
                    atriumAccount.ActivationDate = DateTime.Today;
                    atriumAccount.ExpirationDate = null;
                    accountsToUpdate.Add(atriumAccount);
                    return atriumAccount;
                }
                AtriumPersonAccount deactivateAccount()
                {
                    atriumAccount.StatusId = _processDataConfiguration.AccountInactiveStatusId;
                    atriumAccount.ExpirationDate = DateTime.Today;
                    accountsToUpdate.Add(atriumAccount);
                    return atriumAccount;
                }
                AtriumPersonAccount createAccount()
                {   // no beginning balance for bear-bucks-charge-to-student account
                    if (SetAccount(atriumPerson, _processDataConfiguration.BearbucksChargeToStudentAccountAccountDefinitionId, null, out AtriumPersonAccount atriumChargeToStudentAccount))
                        accountsToAssign.Add(atriumChargeToStudentAccount);
                    return atriumChargeToStudentAccount;
                }
            }

        }


        /// <summary>
        /// clear student accounts
        /// </summary>
        private List<AtriumPersonAccount> ClearStudentAccounts(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            var accountsToUpdate = new List<AtriumPersonAccount>();
            clearChargeToStudentAccount();
            return accountsToUpdate;
            void clearChargeToStudentAccount()
            {
                var atriumAccount = atriumPerson.Accounts.Where(a => a.AccountDefinitionId == _processDataConfiguration.BearbucksChargeToStudentAccountAccountDefinitionId).FirstOrDefault();
                if (atriumAccount != null) deactivateAccount();
                AtriumPersonAccount deactivateAccount()
                {
                    atriumAccount.StatusId = _processDataConfiguration.AccountInactiveStatusId;
                    atriumAccount.ExpirationDate = DateTime.Today;
                    accountsToUpdate.Add(atriumAccount);
                    return atriumAccount;
                }
            }
        }

        #endregion
        #region WORKER

        /// <summary>
        /// set worker labels
        /// </summary>
        /// <param name="workingSet"></param>
        /// <param name="atriumPerson"></param>
        private void SetWorkerLabels(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            SetLabel(atriumPerson, _processDataConfiguration.WorkerIdLabelId, workingSet.atmp_emplid);
        }

        /// <summary>
        /// clear worker labels
        /// </summary>
        /// <param name="workingSet"></param>
        /// <param name="atriumPerson"></param>
        private void ClearWorkerLabels(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            SetLabel(atriumPerson, _processDataConfiguration.WorkerIdLabelId, null);
        }


        /// <summary>
        /// set worker demographics
        /// </summary>
        /// <param name="workingSet"></param>
        /// <param name="atriumPerson"></param>
        /// <exception cref="Exception"></exception>
        private void SetWorkerDemographics(WorkingSet workingSet, AtriumPerson atriumPerson)
        {

            SetDemographic(atriumPerson, _processDataConfiguration.PersonTypeDemographicId, _processDataConfiguration.PersonTypeWorkerDemographicOptionId);
            SetDemographic(atriumPerson, _processDataConfiguration.CampusDemographicDemographicId, FindCampusDemographicOption(workingSet.atmp_campus));
            SetDemographic(atriumPerson, _processDataConfiguration.WorkerPayrollCycleDemographicId,
                workingSet.atmp_e_payrollcycle.Trim().ToUpper()
                    switch
                {
                    "BIWEEKLY" => _processDataConfiguration.WorkerPayrollCycleBiWeeklyDemographicOptionId,
                    "MONTHLY" => _processDataConfiguration.WorkerPayrollCycleMonthlyDemographicOptionId,
                    _ => null
                });
            SetDemographic(atriumPerson, _processDataConfiguration.WorkerEmployeeStatusDemographicId,
                workingSet.atmp_e_hcm_status.Trim().ToUpper()
                    switch
                {
                    "ACTIVE" => _processDataConfiguration.WorkerActiveEmployeeDemographicOptionId,
                    "INACTIVE" => _processDataConfiguration.WorkerInactiveEmployeeDemographicOptionId,
                    "ON LEAVE" => _processDataConfiguration.WorkerOnLeaveEmployeeDemographicOptionId,
                    "TERMINATED" => _processDataConfiguration.WorkerTerminatedEmployeeDemographicOptionId,
                    "RETIRED" => _processDataConfiguration.WorkerRetiredEmployeeDemographicOptionId,
                    _ => null
                });
        }

        /// <summary>
        /// clear worker demographics
        /// </summary>
        /// <param name="workingSet"></param>
        /// <param name="atriumPerson"></param>
        private void ClearWorkerDemographics(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            SetDemographic(atriumPerson, _processDataConfiguration.PersonTypeDemographicId, null);
            //            SetDemographic(atriumPerson, _processDataConfiguration.CampusDemographicDemographicId, FindCampusDemographicOption(workingSet.atmp_campus));
            SetDemographic(atriumPerson, _processDataConfiguration.WorkerPayrollCycleDemographicId, null);
            SetDemographic(atriumPerson, _processDataConfiguration.WorkerEmployeeStatusDemographicId, null);
        }


        /// <summary>
        /// set worker tags
        /// </summary>
        /// <returns>
        /// list of tags to revoke to complete the update
        /// </returns>
        private List<AtriumPersonTag> SetWorkerTags(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            var tagsToRevoke = new List<AtriumPersonTag>();
            if (SetTag(atriumPerson, _processDataConfiguration.WorkerPayrollDeductAllowedTagId, workingSet.atmp_e_payrolldeduct_allow, out AtriumPersonTag atriumPersonTag))
                tagsToRevoke.Add(atriumPersonTag);
            return tagsToRevoke;
        }

        /// <summary>
        /// clear worker tags
        /// </summary>
        /// <param name="workingSet"></param>
        /// <param name="atriumPerson"></param>
        /// <returns></returns>
        private List<AtriumPersonTag> ClearWorkerTags(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            var tagsToRevoke = new List<AtriumPersonTag>();
            if (SetTag(atriumPerson, _processDataConfiguration.WorkerPayrollDeductAllowedTagId, "N", out AtriumPersonTag atriumPersonTag))
                tagsToRevoke.Add(atriumPersonTag);
            return tagsToRevoke;
        }


        /// <summary>
        /// set worker accounts
        /// </summary>
        private (List<AtriumPersonAccount>, List<AtriumPersonAccount>) SetWorkerAccounts(WorkingSet workingSet, AtriumPerson atriumPerson)
        {
            var accountsToAssign = new List<AtriumPersonAccount>();
            var accountsToUpdate = new List<AtriumPersonAccount>();
            setBearbucksAccount();
            return (accountsToAssign, accountsToUpdate);

            void setBearbucksAccount()
            {   // zero starting balance on bearbucks account
                if (SetAccount(atriumPerson, _processDataConfiguration.BearbucksAccountDefinitionId, 0, out AtriumPersonAccount atriumBearbucksAccount))
                    accountsToAssign.Add(atriumBearbucksAccount);
            }
        }

        /// <summary>
        /// clear worker accounts
        /// </summary>
        /// <param name="workingSet"></param>
        /// <param name="atriumPerson"></param>
        /// <returns></returns>
        private List<AtriumPersonAccount> ClearWorkerAccounts(WorkingSet workingSet, AtriumPerson atriumPerson)
        {   // none...return empty lisat
            var accountsToUpdate = new List<AtriumPersonAccount>();
            return accountsToUpdate;
        }

        #endregion
        #region Helpers


        /// <summary>
        /// set a card
        /// </summary>
        /// <remarks>
        /// creates the card if it doesn't exist and a card number or value was provided
        /// updates the card if it exists and the card number or value was provided
        /// removes the card if it exists and the card number or value was not provided
        /// </remarks>
        private void SetCard(AtriumPerson atriumPerson, int cardTypeId, string cardNumberOrValue = null)
        {

            var card = atriumPerson.Cards.Where(c => c.CardTypeId == cardTypeId).FirstOrDefault();
            _ = (!string.IsNullOrEmpty(cardNumberOrValue?.Trim()), card) switch
            {
                (true, null) => createCard(),
                (true, not null) => updateCard(),
                (false, not null) => deleteCard(),
                (false, null) => null
            };
            AtriumPersonCard createCard()
            {
                card = new AtriumPersonCard()
                {
                    CardTypeId = cardTypeId
                };
                atriumPerson.Cards.Add(card);
                return updateCard();
            }
            AtriumPersonCard updateCard()
            {
                card.CardStatusId = _processDataConfiguration.CardActiveStatusId;
                card.CardNumberOrValue = cardNumberOrValue;
                return card;
            }
            AtriumPersonCard deleteCard()
            {
                atriumPerson.Cards.Remove(card);
                return null;
            }
        }

        /// <summary>
        /// set email
        /// </summary>
        /// <remarks>
        /// creates the email if it doesn't exist and an email addresswas provided
        /// updates the email if it exists and the email address was provided
        /// removes the email if it exists and the email address not provided (by setting address to null)
        /// </remarks>
        private void SetEmail(AtriumPerson atriumPerson, int emailTypeId, string emailAddress)
        {
            var email = atriumPerson.Emails.Where(e => e.TypeId == emailTypeId).FirstOrDefault();
            _ = (!string.IsNullOrEmpty(emailAddress?.Trim()), email) switch
            {
                (true, null) => createEmail(),
                (true, not null) => updateEmail(),
                (false, not null) => deleteEmail(),
                (false, null) => null
            };

            AtriumPersonEmail createEmail()
            {
                email = new AtriumPersonEmail()
                {
                    TypeId = emailTypeId
                };
                atriumPerson.Emails.Add(email);
                return updateEmail();
            }
            AtriumPersonEmail updateEmail()
            {
                email.EmailAddress = emailAddress;
                return email;
            }
            AtriumPersonEmail deleteEmail()
            {
                email.EmailAddress = "";
                return email;
            }

        }

        /// <summary>
        /// set a label
        /// </summary>
        /// <remarks>
        /// creates the label if it doesn't exist and a name was provided
        /// updates the label if it exists and the name was provided
        /// removes the label if it exists and the name was not provided
        /// </remarks>
        private void SetLabel( AtriumPerson atriumPerson, int labelTypeId, string labelName)
        {
            var label = atriumPerson.Labels.Where(l => l.LabelTypeId == labelTypeId ).FirstOrDefault();
            _ = (!string.IsNullOrEmpty(labelName?.Trim()), label) switch
            {
                (true, null) => createLabel(),
                (true, not null) => updateLabel(),
                (false, not null) => deleteLabel(),
                (false, null) => null
            };

            AtriumPersonLabel createLabel()
            {
                label = new AtriumPersonLabel()
                {
                    LabelTypeId = labelTypeId
                };
                atriumPerson.Labels.Add(label);
                return updateLabel();
            }

            AtriumPersonLabel updateLabel()
            {
                label.LabelName = labelName;
                return label;
            }

            AtriumPersonLabel deleteLabel()
            {   // delete by setting value to empty string
                label.LabelName = string.Empty;
                return label;
            }
        }

        /// <summary>
        /// set a demographic
        /// </summary>
        /// <remarks>
        /// creates the demographic if it doesn't exist and an option was provided
        /// updates the demographic if it exists and the option was provided
        /// removes the demographic if it exists and the option was not provided
        /// </remarks>
        private void SetDemographic(AtriumPerson atriumPerson, int demographicId, int? optionId = null)
        {
            var demographic = atriumPerson.Demographics.Where(d => d.DemographicId == demographicId).FirstOrDefault();
            _ = (optionId, demographic) switch
            {
                (not null, null) => createDemographic(),
                (not null, not null) => updateDemographic(),
                (null, not null) => deleteDemographic(),
                (null, null) => null
            };

            AtriumPersonDemographic createDemographic()
            {
                demographic = new AtriumPersonDemographic()
                {
                    DemographicId = demographicId
                };
                atriumPerson.Demographics.Add(demographic);
                return updateDemographic();
            }
            AtriumPersonDemographic updateDemographic()
            {
                demographic.Option = optionId;
                return demographic;
            }
            AtriumPersonDemographic deleteDemographic()
            {
                demographic.Option = null;
                return demographic;
            }
        }


        /// <summary>
        /// set a tag from a parsable bool string (including Y/N)
        /// </summary>
        /// <remarks>
        /// creates the tag if it doesn't exist and the value is true
        /// updates the tag if it exists and the value is true
        /// removes the tag if it exists and the value is false
        /// </remarks>
        bool SetTag(AtriumPerson atriumPerson, int tagId, string isSet, out AtriumPersonTag atriumPersonTag)
        {
            bool? theValue = null;

            // Y/N?
            if (isSet.Trim().Equals("Y", StringComparison.InvariantCultureIgnoreCase))
                theValue = true;

            if (isSet.Trim().Equals("N", StringComparison.InvariantCultureIgnoreCase))
                theValue = false;

            // if not Y/N, is it bool?
            if (theValue == null && bool.TryParse(isSet.Trim(), out bool isTrue))
                theValue = isTrue;

            // set it, default to false
            return SetTag(atriumPerson, tagId, theValue.GetValueOrDefault(false), out atriumPersonTag);
        }

        /// <summary>
        /// set a tag
        /// </summary>
        /// <remarks>
        /// creates the tag if it doesn't exist and the value is true
        /// updates the tag if it exists and the value is true
        /// removes the tag if it exists and the value is false
        /// </remarks>
        /// <returns>
        ///  TRUE if the tag must be specifically revoked
        /// </returns>
        bool SetTag(AtriumPerson atriumPerson, int tagId, bool isTrue, out AtriumPersonTag atriumPersonTag)
        {
            var tag = atriumPerson.Tags.Where(t => t.TagId == tagId).FirstOrDefault();

            var revokeTheTag =
                (isTrue, tag) switch
                {
                    (true, null) => createTag(),
                    (true, not null) => deleteTag(),
                    (false, null) => false,
                    (false, not null) => removeTag()
                };
            atriumPersonTag = tag;
            return revokeTheTag;
           

            bool createTag()
            {
                tag =
                    new AtriumPersonTag()
                    {
                        TagId = tagId
                    };
                atriumPerson.Tags.Add(tag);
                return false;
            }
            bool deleteTag()
            {
                atriumPerson.Tags.Remove(tag);
                return false;
            }

            bool removeTag()
            {
                atriumPerson.Tags.Remove(tag);
                return true;
            }
        }

        /// <summary>
        /// set (assign) an account
        /// </summary>
        /// <remarks>
        ///  Only creates an account if it does not exist
        /// </remarks>
        private bool SetAccount(AtriumPerson person, int accountDefinitionId, int? balance, out AtriumPersonAccount atriumPersonAccount)
        {
            var atriumAccount = person.Accounts.Where(a => a.AccountDefinitionId == accountDefinitionId).FirstOrDefault();
            if (atriumAccount == null)
            {
                atriumAccount = new AtriumPersonAccount()
                {
                    AccountDefinitionId = accountDefinitionId,
                    ActivationDate = DateTime.Today,
                    Balance = balance,
                    OfflineCreditLimit = 0,
                    OnlineCreditLimit = 0
                };
                atriumPersonAccount = atriumAccount;
                return true;
            }
            else
                atriumPersonAccount = atriumAccount;

            return false;
        }
        #endregion

    }
}
