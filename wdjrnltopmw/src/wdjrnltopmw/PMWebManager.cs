using EA.Email.Validation;
using EA.PMWeb.Core;
using EA.PMWeb.Core.Models.Companies.svc;
using EA.PMWeb.Core.ViewModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using wdjrnltopmw.Models;
using wdjrnltopmw.Options;

namespace wdjrnltopmw
{
    public interface IPMWebManager
    {
        JournalEntryViewModel GetJournal(InputToPMWebJournal workdayjournal);
        Task ProcessJournalAsync(InputToPMWebJournal workdayjournal, List<ValidationError> validationError, FormattedErrors formatedErrors);
        bool CheckJournalEntriesServiceAlive();
        string CorrelationId { get; set; }

    }

    public class PMWebManager : IPMWebManager
    {
        private readonly IPMWebProvider _pmwebProvider;
        private readonly ILogger<PMWebManager> _logger;
        private string correlationId;
        private readonly DRATaskOptions _draTaskOptions;

        public PMWebManager(IPMWebProvider pmwebProvider, ILogger<PMWebManager> logger, DRATaskOptions draTaskOptions)
        {
            _pmwebProvider = pmwebProvider;
            _logger = logger;
            _draTaskOptions = draTaskOptions;
        }

        public string CorrelationId
        {
            get { return correlationId; }
            set
            {
                correlationId = value;
            }
        }

        public const string Sucessmessage = "S";

        #region [====================== Get Journal data from PMWeb ==================]

        public JournalEntryViewModel GetJournal(InputToPMWebJournal workdayjournal)
        {
            if (workdayjournal.JournalLineWID == string.Empty)
            {
                return _pmwebProvider.GetJournalEntryById(workdayjournal.OperationalTransaction).GetAwaiter().GetResult();
            }
            else
            {
                return _pmwebProvider.GetJournalEntryById(workdayjournal.JournalLineWID).GetAwaiter().GetResult();
            }
        }
        #endregion

        #region [============ Mapping PMWeb data with local model object =============]

        public JournalEntryViewModel PmwebdataMap(InputToPMWebJournal journaldata, JournalEntryViewModel journalViewModel)
        {
            var draId = _draTaskOptions.TaskID;

            try
            {
                journalViewModel.Reference = journaldata.JournalSource != null && journaldata.JournalSource == "Manual Journal" ? journaldata.JournalNumber :
                                            (journaldata.JournalNumber != null && journaldata.JournalNumber != string.Empty ? journaldata.JournalNumber :
                                             journaldata.OperationalTransaction != null && journaldata.OperationalTransaction != string.Empty ? journaldata.OperationalTransaction
                                           : string.Empty);
                journalViewModel.RecordNumber = journaldata.JournalLineWID;
                journalViewModel.ProjectNumber = journaldata.ProjectNumber;
                journalViewModel._LastUpdateDate = Convert.ToDateTime(journaldata.AccountingDate);
                journalViewModel.Type = journaldata.JournalSource;
                journalViewModel.Status = "Approved";
                journalViewModel.Description = (journaldata.Description != null && journaldata.Description != string.Empty ? journaldata.Description :
                                           journaldata.JournalSource != null && journaldata.JournalSource != string.Empty ? journaldata.JournalSource
                                         : string.Empty);

                if (journalViewModel.JournalEntryDetailInfo == null)
                {
                    journalViewModel.JournalEntryDetailInfo = new List<JournalEntryDetailViewModel>();

                    for (int i = 0; i < 2; i++)
                    {
                        JournalEntryDetailViewModel info = new JournalEntryDetailViewModel();

                        info.Description = journaldata.Description;
                        info.TotalAmount = decimal.Parse(journaldata.Amount);
                        info.ProjectNumber = journaldata.ProjectNumber;
                        if (i == 0)
                            info.WorksheetColumn = journaldata.HardCoded1;
                        else
                            info.WorksheetColumn = journaldata.HardCoded2;
                        info.Period = journaldata.CalculatedUsingAccountingDate;
                        info.CostCode = journaldata.CostCode;
                        info.Notes = journaldata.JournalSource;
                        info._LastUpdateDate = Convert.ToDateTime(journaldata.AccountingDate);
                        info.ClientId = "";
                        info.CurrencyCode = "";
                        info.Field1 = "";
                        info.Field10 = "";
                        info.Field2 = "";
                        info.Field3 = "";
                        info.Field4 = "";
                        info.Field5 = "";
                        info.Field6 = "";
                        info.Field7 = "";
                        info.Field8 = "";
                        info.Field9 = "";
                        info.ReqCodeType = "";
                        info.UOM = "";
                        info._CostCodeDescription = "";
                        info._CurrencyName = "";
                        info._LastUpdateBy = "";
                        info._ProjectName = "";
                        info._ReqCodeName = "";
                        journalViewModel.JournalEntryDetailInfo.Add(info);
                    }
                }
                else
                {
                    journalViewModel.JournalEntryDetailInfo.ForEach(c =>
                    {
                        c.Description = journaldata.Description; c.TotalAmount = decimal.Parse(journaldata.Amount); c.Period = journaldata.CalculatedUsingAccountingDate;
                        c.CostCode = journaldata.CostCode; c.Notes = journaldata.JournalSource; c.ProjectNumber = journaldata.ProjectNumber; c._LastUpdateDate = Convert.ToDateTime(journaldata.AccountingDate);
                    });
                    for (int i = 0; i < journalViewModel.JournalEntryDetailInfo.Count; i++)
                    {
                        if (i == 0)
                            journalViewModel.JournalEntryDetailInfo[i].WorksheetColumn = journaldata.HardCoded1;
                        else
                            journalViewModel.JournalEntryDetailInfo[i].WorksheetColumn = journaldata.HardCoded2;
                    }
                }

                return journalViewModel;
            }
            catch (Exception ex)
            {
                var message = ex.ToString();
                _logger.LogInformation($"{draId},{CorrelationId}, Error while Adding records to PMWeb Journal." + message);
                JournalEntryViewModel model = new JournalEntryViewModel();
                return model;
            }
        }

        #endregion

        #region [====================== Add, Update records to PMWeb ==================]

        public async Task ProcessJournalAsync(InputToPMWebJournal workdayjournal, List<ValidationError> validationError, FormattedErrors formattedError)
        {
            var draId = _draTaskOptions.TaskID;
            try
            {
                if (!workdayjournal.IsValid(ValidationSeverity.Information))
                {
                    workdayjournal.Status = JournalToPMWebStatusEnum.ValidationFailed.ToString();
                    workdayjournal.Message = "Journal Error: ObjectIdentifier=" + workdayjournal.ObjectIdentifier + "Error Messages: " + string.Join(",", workdayjournal.Errors.Select(t => t.Message));
                    formattedError.AddError(workdayjournal.JournalNumber, workdayjournal.OperationalTransaction, workdayjournal.Message, "PMWeb API", workdayjournal.OperationalTransaction);
                    validationError.AddRange(workdayjournal.Errors);
                    return;
                }

                var paymentvalues = GetJournal(workdayjournal);
                var returnInfo = new ResultInfoViewModel();

                if (paymentvalues == null)
                {
                    var journalViewModel = new JournalEntryViewModel();
                    journalViewModel.Category = "";
                    journalViewModel.ClientId = "";
                    journalViewModel.CurrencyCode = "";
                    journalViewModel.ProgramCode = "";
                    journalViewModel._CurrencyName = "";
                    journalViewModel._LastUpdateBy = "";
                    journalViewModel._ProgramName = "";
                    journalViewModel._ProjectName = "";

                    JournalEntryViewModel viewmodel = PmwebdataMap(workdayjournal, journalViewModel);
                    var JosnConvert = JsonConvert.SerializeObject(viewmodel);
                    var result = await _pmwebProvider.AddJournalEntriesAsync(viewmodel);

                    returnInfo = result?.First();
                    if (result?.First().StatusCode == "S" && result.Count == 3)
                    {

                        if (result[0].StatusCode == "S" && result[1].StatusCode != "S" && result[1].ObjectType.ToLower() != "Journal Entry Detail")
                        {
                            returnInfo.StatusCode = "F";
                            returnInfo.StatusMessage = "Journal Entry added Successfully but " + result[1].ObjectType + " not added. Error adding Journal Entry details : " + result[1].StatusMessage;

                        }
                        else if (result[1].StatusCode == "S" && result[2].StatusCode != "S" && result[2].ObjectType.ToLower() != "Journal Entry Detail")
                        {
                            returnInfo.StatusCode = "F";
                            returnInfo.StatusMessage = "Journal Entry added Successfully but " + result[2].ObjectType + " not added. Error adding Journal Entry details : " + result[2].StatusMessage;

                        }
                        else
                        {
                            returnInfo.StatusCode = "S";
                            returnInfo.StatusMessage = "Journal Entry and Journal Entry details Added Successfully";
                        }
                    }
                    else
                    {
                        returnInfo.StatusCode = "F";
                        returnInfo.StatusMessage = "Failed " + result[0].ObjectType + " not added. " + result[0].StatusMessage;
                        ValidationError erro = new ValidationError();
                        erro.Message = returnInfo.StatusMessage;
                        erro.ClassName = nameof(ProcessJournalAsync);
                        erro.ObjectIdentifier = $"JournalNumber : {workdayjournal.JournalNumber}, OperationalTransaction :{workdayjournal.OperationalTransaction}, JournalLineWID : {workdayjournal.JournalLineWID}";
                        formattedError.AddError(workdayjournal.JournalLineWID, "JournalWID", erro.Message, "PMWeb API", workdayjournal.OperationalTransaction);
                        validationError.Add(erro);
                        return;
                    }

                    if (returnInfo.StatusCode == Sucessmessage)
                    {
                        workdayjournal.Message = $"Successfully Added journal record: {workdayjournal.ProjectNumber}";
                        workdayjournal.Status = JournalToPMWebStatusEnum.Successful.ToString();
                        return;
                    }
                    else
                    {
                        ValidationError erro = new ValidationError();
                        _logger.LogError($"{draId}, {CorrelationId}, Error Addinging records PMWeb journal. Error Messages: {result?.First().StatusMessage}");
                        erro.Message = "Journal Error: ObjectIdentifier= " + workdayjournal.ObjectIdentifier + "Error Messages: " + result?.First().StatusMessage;
                        erro.ClassName = nameof(ProcessJournalAsync);
                        erro.ObjectIdentifier = $"JournalNumber : {workdayjournal.JournalNumber}, OperationalTransaction: {workdayjournal.OperationalTransaction}, JournalLineWID : {workdayjournal.JournalLineWID}, ";
                        formattedError.AddError(workdayjournal.JournalNumber, workdayjournal.OperationalTransaction, erro.Message, "PMWeb API", workdayjournal.OperationalTransaction);
                        validationError.Add(erro);
                        return;
                    }
                }
                else
                {
                    JournalEntryViewModel viewmodel = PmwebdataMap(workdayjournal, paymentvalues);
                    var JosnConvert = JsonConvert.SerializeObject(viewmodel);
                    var result = await _pmwebProvider.UpdateJournalEntriesAsync(viewmodel);

                    returnInfo = result?.First();

                    if (result?.First().StatusCode == "S")
                    {
                        if (viewmodel.JournalEntryDetailInfo != null && viewmodel.JournalEntryDetailInfo.Where(i => i.SystemId == 0).Any())
                        {

                            if (result[0].StatusCode == "S" && result[1].StatusCode != "S" && result[1].ObjectType.ToLower() != "Journal Entry Detail")
                            {
                                returnInfo.StatusCode = "F";
                                returnInfo.StatusMessage = "Journal Entry Updated Successfully but " + result[1].ObjectType + " not updated Error updating Journal details. " + result[1].StatusMessage;
                            }
                            else if (result[1].StatusCode == "S" && result[2].StatusCode != "S" && result[2].ObjectType.ToLower() != "Journal Entry Detail")
                            {
                                returnInfo.StatusCode = "F";
                                returnInfo.StatusMessage = "Journal Entry Updated Successfully but " + result[2].ObjectType + " not updated Error updating Journal details. " + result[2].StatusMessage;
                            }
                            else
                            {
                                returnInfo.StatusMessage = "Journal Entry and Journal Entry detils Updated Successfully";
                            }
                        }
                        else
                        {
                            if (result.Count == 3)
                            {
                                if (result[1].StatusCode != "S" && result[1].ObjectType.ToLower() != "Journal Entry Detail")
                                {
                                    returnInfo.StatusCode = "F";
                                    returnInfo.StatusMessage = "Journal Entry Updated Successfully but Journal Entry detils not updated. " + result[1].StatusMessage;
                                }
                                else if (result[2].StatusCode != "S" && result[2].ObjectType.ToLower() != "Journal Entry Detail")
                                {
                                    returnInfo.StatusCode = "F";
                                    returnInfo.StatusMessage = "Journal Entry Updated Successfully but Journal Entry detils not updated. " + result[2].StatusMessage;
                                }
                                else
                                {
                                    returnInfo.StatusCode = "S";
                                    returnInfo.StatusMessage = "Journal Entry and Journal Entry details Updated Successfully";
                                }

                            }
                            else
                            {
                                returnInfo.StatusCode = "F";
                                returnInfo.StatusMessage = "Failed " + result[0].ObjectType + " not update missing Journal Detail lines. " + result[0].StatusMessage;
                                ValidationError erro = new ValidationError();
                                erro.Message = returnInfo.StatusMessage;
                                erro.ClassName = nameof(ProcessJournalAsync);
                                erro.ObjectIdentifier = $"JournalNumber : {workdayjournal.JournalNumber}, OperationalTransaction: {workdayjournal.OperationalTransaction}, JournalLineWID : {workdayjournal.JournalLineWID}";
                                formattedError.AddError(workdayjournal.JournalNumber, workdayjournal.OperationalTransaction, erro.Message, "PMWeb API", workdayjournal.OperationalTransaction);
                                validationError.Add(erro);
                                return;
                            }
                        }
                    }
                    else
                    {
                        returnInfo.StatusCode = "F";
                        returnInfo.StatusMessage = "Failed " + result[0].ObjectType + " not update. " + result[0].StatusMessage;
                        ValidationError erro = new ValidationError();
                        erro.Message = returnInfo.StatusMessage;
                        erro.ClassName = nameof(ProcessJournalAsync);
                        erro.ObjectIdentifier = $"JournalNumber : {workdayjournal.JournalNumber}, OperationalTransaction: {workdayjournal.OperationalTransaction}, JournalLineWID : {workdayjournal.JournalLineWID}";
                        formattedError.AddError(workdayjournal.JournalNumber, workdayjournal.OperationalTransaction, erro.Message, "PMWeb API", workdayjournal.OperationalTransaction);
                        validationError.Add(erro);
                        return;

                    }
                    if (returnInfo.StatusCode == Sucessmessage)
                    {
                        workdayjournal.Message = $"Successfully Updated journal record: {workdayjournal.ProjectNumber}";
                        workdayjournal.Status = JournalToPMWebStatusEnum.Successful.ToString();
                        return;
                    }
                    else
                    {
                        ValidationError erro = new ValidationError();
                        _logger.LogError($"{draId}, {CorrelationId}, Error Updating records PMWeb journal. Error Messages: { result?.First().StatusMessage}");
                        erro.Message = "Journal Error: ObjectIdentifier=" + workdayjournal.ObjectIdentifier + "Error Messages: " + result?.First().StatusMessage;
                        erro.ClassName = nameof(ProcessJournalAsync);
                        erro.ObjectIdentifier = $"JournalNumber : {workdayjournal.JournalNumber}, OperationalTransaction: {workdayjournal.OperationalTransaction}, JournalLineWID : {workdayjournal.JournalLineWID}";
                        formattedError.AddError(workdayjournal.JournalNumber, workdayjournal.OperationalTransaction, erro.Message, "PMWeb API", workdayjournal.OperationalTransaction);
                        validationError.Add(erro);
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                var message = ex.ToString();
                ValidationError erro = new ValidationError();
                _logger.LogError($"{draId}, {CorrelationId}, Error Adding or updating records to PMWeb journal." + message);
                erro.Message = "Journal Error: ObjectIdentifier=" + workdayjournal.ObjectIdentifier + "Error Messages: " + message;
                erro.ClassName = nameof(ProcessJournalAsync);
                erro.ObjectIdentifier = $"JournalNumber : {workdayjournal.JournalNumber}, OperationalTransaction: {workdayjournal.OperationalTransaction}, JournalLineWID : {workdayjournal.JournalLineWID} ";
                formattedError.AddError(workdayjournal.JournalNumber, workdayjournal.OperationalTransaction, erro.Message, "PMWeb API", workdayjournal.OperationalTransaction);
                validationError.Add(erro);
                return;
            }
        }

        #endregion

        #region [=============== Check Service Alive from PMWeb Service ===============]
        public bool CheckJournalEntriesServiceAlive()
        {
            return _pmwebProvider.CheckJournalEntriesServiceAlive().GetAwaiter().GetResult();
        }
        #endregion

    }
}
