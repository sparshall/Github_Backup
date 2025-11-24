using System;
using System.Collections.Generic;

namespace EA.PMWeb.Core.ViewModels
{
    public class CompanyViewModel
    {
        public string Abbreviation { get; set; }
        public string AccountNumber { get; set; }
        public List<AddressViewModel> Addresses { get; set; }
        public bool ApprovedBidder { get; set; }
        public string BillingTerms { get; set; }
        public string ClientId { get; set; }
        public string CompanyID { get; set; }
        public List<ContactViewModel> Contacts { get; set; }
        public string Country { get; set; }
        public List<DepartmentViewModel> Departments { get; set; }
        public string Elevation { get; set; }
        public string FederalTaxID { get; set; }
        public string GoogleAddress { get; set; }
        public List<InsuranceViewModel> Insurances { get; set; }
        public bool IsActive { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Name { get; set; }
        public bool Occupant { get; set; }
        public string Reference { get; set; }
        public string StateTaxID { get; set; }
        public int SystemId { get; set; }
        public string Type { get; set; }
        public DateTimeOffset CreateDate { get; set; }
        public string LastUpdateBy { get; set; }
        public DateTimeOffset LastUpdateDate { get; set; }
    }
}