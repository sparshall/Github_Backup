using EA.Email.Validation;
using EA.Maximo.Models.MXmxwo;
using EA.Maximo.Services;
using maxispisdtowd.Data;
using maxispisdtowd.Models;
using maxispisdtowd.Options;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace maxispisdtowd
{
    public interface IMaximoService
    {

        Task<List<MaxispToWdSource>> ProcessWOFromMaximoAsync(List<ValidationError> validationErrors, DateTimeOffset? LastRunDatetime);
        List<MaxispToWdDestination> ProcessMembers(List<ValidationError> validationErrors, List<MaxispToWdSource> sourceList);
        string CorrelationId { get; set; }
    }
    public class MaximoService : IMaximoService
    {
        private readonly DRATaskOptions _draTaskOptions;
        private readonly IMaximoMXwoService _maximoService;
        private readonly ILogger<MaximoService> _logger;
        private readonly IIntegrationDatabaseWrapper _integrationDatabaseWrapper;
        private readonly IMulesoftService _mulesoftService;
        private readonly IntDBContext _intDBContext;

        private string correlationId;

        public string CorrelationId
        {
            get { return correlationId; }
            set
            {
                correlationId = value;
            }
        }

        public MaximoService(IMaximoMXwoService maximoService, ILogger<MaximoService> logger, DRATaskOptions draTaskOptions,
            IIntegrationDatabaseWrapper integrationDatabaseWrapper,
            IMulesoftService mulesoftService, IntDBContext intDBContext)
        {
            _maximoService = maximoService;
            _logger = logger;
            _draTaskOptions = draTaskOptions;
            _integrationDatabaseWrapper = integrationDatabaseWrapper;
            _mulesoftService = mulesoftService;
            _intDBContext = intDBContext;
        }

        public async Task<List<MaxispToWdSource>> ProcessWOFromMaximoAsync(List<ValidationError> validationError, DateTimeOffset? LastRunDatetime)
        {
            var DRAId = _draTaskOptions.TaskID;
            var sourceMaximoList = new List<MaxispToWdSource>();

            try
            {
                MXwo response = await _maximoService.GetMXwoAsync(LastRunDatetime.Value.ToString("yyyy-MM-dd"), 1);

                sourceMaximoList.AddRange(MapMaxisoToWdSource(response.member));
                int totalPagesInDelta = response?.responseInfo?.totalPages > 0 ? response.responseInfo.totalPages : 0;
                if (totalPagesInDelta > 1)//since it has already run for first page
                {
                    for (int page = 2; page <= totalPagesInDelta; page++)
                    {
                        MXwo responsenext = await _maximoService.GetMXwoAsync(LastRunDatetime.Value.ToString("yyyy-MM-dd"), page);
                        sourceMaximoList.AddRange(MapMaxisoToWdSource(responsenext.member));
                    }
                }
            }
            catch (Exception Ex)
            {
                var message = Ex.ToString();
                _logger.LogError($"{ DRAId}, { correlationId}, Task: Error while communicating through Maximo Service Mxwo." + message);
                throw new Exception($"{ DRAId}, { correlationId }, Task: Error while communicating through Maximo Service Mxwo." + message);
            }
            return sourceMaximoList;
        }

        private List<MaxispToWdSource> MapMaxisoToWdSource(Member[] members)
        {
            try
            {
                var MappingData = members.Select(
                 x =>
                 {
                     double lineItemAmount = x.actmatcost + x.actlabcost2 + x.actservcost;
                     return new MaxispToWdSource
                     {
                         RecordType = "H,L",
                         MaximoWoId = "MX" + x.wonum,
                         DateSentToWd = DateTime.UtcNow,
                         MaximoIsp = x.MaximoIsp,
                         WoDescription = x.wonum + " - " + x.description,
                         //WoDescription = Regex.Replace( Regex.Replace( String.IsNullOrEmpty(x.description_longdescription)? string.Empty : x.description_longdescription.Replace("\r", " ").Replace("\n",  " ").Trim() , "<(.|\n)*?>" , "") , " {2,}" , " "),
                         SequentialLine = "1",
                         RevenueCategory = x.RevenueCategory,
                         SpendCategory = x.SpendCategory,
                         LineItemAmount = lineItemAmount,
                         WuPeopleId = x.onbehalfof,
                         CompletedDate = x.actfinish,
                         CostCenter = x.CostCenter,
                         CompanyCode = x.CompanyCode,
                         MaxDescription = "Labor: $" + (x.actlabcost2 > 0.0 ? Math.Round(x.actlabcost2, 2).ToString("F") : "0.00") //Labor
                                          + "; Materials: $" + (x.actmatcost > 0.0 ? Math.Round(x.actmatcost, 2).ToString("F") : "0.00")
                                          + "; Services: $" + (x.actservcost > 0.0 ? Math.Round(x.actservcost, 2).ToString("F") : "0.00")
                     };
                 }
                 ).ToList();

                return MappingData;
            }
            catch (Exception ex)
            {
                var message = ex.ToString();
                var list = new List<MaxispToWdSource>();
                return list;
            }
        }
        public List<MaxispToWdDestination> ProcessMembers(List<ValidationError> validationErrors, List<MaxispToWdSource> sourceList)
        {
            var DRAId = _draTaskOptions.TaskID;
            var validList = new List<MaxispToWdDestination>();
            var wUpeopleIds = sourceList.Select(i => i.WuPeopleId).ToList();
            _mulesoftService.CorrelationId = correlationId;
            var workers = _mulesoftService.GetAllWorkersAsync(wUpeopleIds).GetAwaiter().GetResult();

            if (workers == -1)
            {
                var message = "GetAllWorkers returned -1.";
                _logger.LogError($"{DRAId}, { correlationId }, Error while calling GetAllWorkers " + message);
                throw new Exception($"{DRAId}, { correlationId }, Error while calling GetAllWorkers " + message);
            }

            foreach (var member in sourceList)
            {
                if (!member.IsValid(ValidationSeverity.Information))
                {
                    member.ValidationStatus = MaxispToWdStatus.ValidationFailed.ToString();
                    member.Message = "Member Error: ObjectIdentifier=" + member.ObjectIdentifier + "Error Messages: " + string.Join(",", member.Errors.Select(t => t.Message));
                    validationErrors.AddRange(member.Errors);
                }
                else
                {
                    var employeeId = _intDBContext.Workers.Where(i => i.UniversalId == member.WuPeopleId).FirstOrDefault()?.WorkerId;

                    if (string.IsNullOrWhiteSpace(employeeId))
                    {

                        member.ValidationStatus = MaxispToWdStatus.ValidationFailed.ToString();
                        member.Message = "Member Error: ObjectIdentifier=" + member.ObjectIdentifier +
                                         "Error Messages: WuPeopleId not found in Mulesoft lookup table";

                        ValidationError error = new ValidationError();
                        error.Message = member.Message;
                        error.ClassName = nameof(_mulesoftService.GetAllWorkersAsync);
                        error.ObjectIdentifier = $"WuPeopleId : {member.WuPeopleId}";
                        validationErrors.Add(error);
                    }
                    else
                    {
                        validList.AddRange(GenerateHLForMaximoWO(member, employeeId));
                        member.ValidationStatus = MaxispToWdStatus.Successful.ToString();
                        member.Message = $"Successfully validated  MaximoWoId: {member.MaximoWoId}";
                    }
                }
            }
            return validList;
        }

        private List<MaxispToWdDestination> GenerateHLForMaximoWO(MaxispToWdSource record, string employeeId)
        {
            var DRAId = _draTaskOptions.TaskID;
            var HLList = new List<MaxispToWdDestination>();
            try
            {
                /*
                Record Type*
                ISD ID
                Document Date*
                Internal Service Provider*
                Header Memo
                */
                var headerrow = new MaxispToWdDestination
                {
                    RecordType = "H",
                    IsdId = record.MaximoWoId,
                    DocumentDate = record.DateSentToWd.ToString("yyyy-MM-dd"),
                    HeaderCompany = "CP00001",
                    InternalServiceProvider = record.MaximoIsp,
                    Currency = "USD",
                    HeaderMemo = record.WoDescription,
                    SalesItem = "",
                    HeaderCostCenter = "",
                    HeaderProgram = "",
                    HeaderGift = "",
                    HeaderProject = "",
                    HeaderFund = "",
                    HeaderFunction = "",
                    HeaderBusinessUnit = "",
                    HeaderRegion = "",
                    HeaderAssignee = "",
                    LineCompany = "",
                    LineNumber = "",
                    Item = "",
                    Description = "",
                    LineMemo = "",
                    RevenueCategory = "",
                    SpendCategory = "",
                    Quantity = "",
                    UnitOfMeasure = "",
                    UnitCost = "",
                    ExtendedAmount = "",
                    Requester = "",
                    DeliveryDate = "",
                    CostCenter = "",
                    Program = "",
                    Gift = "",
                    Grant = "",
                    Project = "",
                    NonCarryforward = "",
                    Fund = "",
                    Function = "",
                    BusinessUnit = "",
                    Region = "",
                    Assignee = "",
                };
                HLList.Add(headerrow);

                /*
                Line Number* 
                Revenue Category
                Spend Category*
                Extended Amount*
                Cost Center*
                */
                var lineItemrow = new MaxispToWdDestination
                {
                    RecordType = "L",
                    IsdId = record.MaximoWoId,
                    DocumentDate = "",
                    HeaderCompany = "",
                    InternalServiceProvider = "",
                    Currency = "",
                    HeaderMemo = "",
                    SalesItem = "",
                    HeaderCostCenter = "",
                    HeaderProgram = "",
                    HeaderGift = "",
                    HeaderProject = "",
                    HeaderFund = "",
                    HeaderFunction = "",
                    HeaderBusinessUnit = "",
                    HeaderRegion = "",
                    HeaderAssignee = "",
                    LineCompany = record.CompanyCode,
                    LineNumber = record.SequentialLine,
                    Item = "",
                    Description = record.MaxDescription,
                    LineMemo = "",
                    RevenueCategory = record.RevenueCategory,
                    SpendCategory = record.SpendCategory,
                    Quantity = "",
                    UnitOfMeasure = "",
                    UnitCost = "",
                    ExtendedAmount = string.Format("{0:0.00}", record.LineItemAmount),
                    Requester = employeeId,
                    DeliveryDate = record.CompletedDate.ToString(),
                    CostCenter = record.CostCenter,
                    Program = "",
                    Gift = "",
                    Grant = "",
                    Project = "",
                    NonCarryforward = "",
                    Fund = "",
                    Function = "",
                    BusinessUnit = "",
                    Region = "",
                    Assignee = "",
                };
                HLList.Add(lineItemrow);

            }
            catch (Exception ex)
            {
                var message = ex.ToString();
                _logger.LogError($"{DRAId}, { correlationId }, Error while creating list for destination " + message);
                throw new Exception($"{DRAId}, { correlationId }, Error while creating list for destination " + message);
            }
            return HLList;
        }
    }
}
