using EA.Email.Validation;
using EA.FileIO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace maxispisdtowd.Models
{
    public class MaxispToWdSource : Validated
    {
        public MaxispToWdSource()
        {
            AddValidationRule(() => string.IsNullOrEmpty(RecordType), "RecordType is requried.");
            AddValidationRule(() => !DateTime.TryParse(Convert.ToString(DateSentToWd), out DateTime date), "DateSentToWd is required.");
            AddValidationRule(() => string.IsNullOrEmpty(MaximoIsp) || !MaximoIsp.StartsWith("ISP", StringComparison.OrdinalIgnoreCase), "MaximoIsp is required and must start with ISP.");
            AddValidationRule(() => string.IsNullOrEmpty(SequentialLine), "SequentialLine is required.");
            AddValidationRule(() => !string.IsNullOrEmpty(RevenueCategory) && !RevenueCategory.StartsWith("RC", StringComparison.OrdinalIgnoreCase), "RevenueCategory,if provided, must start with RC.");
            AddValidationRule(() => string.IsNullOrEmpty(SpendCategory) || !SpendCategory.StartsWith("SC", StringComparison.OrdinalIgnoreCase), "SpendCategory is required and must start with SC.");
            AddValidationRule(() => string.IsNullOrEmpty(Convert.ToString(LineItemAmount)), "LineItemAmount is required.");
            AddValidationRule(() => string.IsNullOrEmpty(WuPeopleId), "WuPeopleId is required.");
            AddValidationRule(() => !DateTime.TryParse(Convert.ToString(CompletedDate), out DateTime date), "CompletedDate is required.");
            AddValidationRule(() => string.IsNullOrEmpty(CostCenter) || !CostCenter.StartsWith("CC", StringComparison.OrdinalIgnoreCase), "CostCenter is required and must start with CC.");
        }

        [PropertyIgnore]
        public override string ObjectIdentifier => $"MaximoWoId: {MaximoWoId} ";
        public int Id { get; set; }
        public string RecordType { get; set; }
        public string MaximoWoId { get; set; }
        public DateTime DateSentToWd { get; set; }
        public string MaximoIsp { get; set; }

        public string WoDescription { get; set; }
        public string MaxDescription { get; set; }
        public string SequentialLine { get; set; }
        public string RevenueCategory { get; set; }
        public string SpendCategory { get; set; }
        public double LineItemAmount { get; set; }
        public string WuPeopleId { get; set; }
        public DateTime CompletedDate { get; set; }
        public string CostCenter { get; set; }
        public string CompanyCode { get; set; }

        [PropertyIgnore]
        public string Message { get; set; }
        [PropertyIgnore]
        public string ValidationStatus { get; set; }

        [PropertyIgnore]
        [NotMapped]
        public new IList<ValidationError> Errors
        {
            get { return base.Errors; }
        }
    }
}
