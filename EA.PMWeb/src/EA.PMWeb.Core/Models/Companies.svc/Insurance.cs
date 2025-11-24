using System;

namespace EA.PMWeb.Core.Models.Companies.svc
{
    public class Insurance
    {
        public decimal Amount { get; set; }
        public string Carrier { get; set; }
        public string ClientId { get; set; }
        public int CompanySystemId { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public bool Inactive { get; set; }
        public string LocationCode { get; set; }
        public string Notes { get; set; }
        public string PolicyNumber { get; set; }
        public string ProjectNumber { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public int SystemId { get; set; }
        public string Type { get; set; }
        public string _LineNumber { get; set; }
        public string _LocationName { get; set; }
        public string _ProjectName { get; set; }
    }

}
