using System;
using System.Collections.Generic;

namespace EA.PMWeb.Core.Models.Companies.svc
{
    public class Company
    {
        public int SystemId { get; set; }
        public string Abbreviation { get; set; }
        public string AccountNumber { get; set; }
        public string BillingTerms { get; set; }
        public string ClientId { get; set; }
        public string CompanyID { get; set; }
        public string Country { get; set; }
        public string Elevation { get; set; }
        public string FederalTaxID { get; set; }
        public string GoogleAddress { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Name { get; set; }
        public string Reference { get; set; }
        public string StateTaxID { get; set; }
        public string Type { get; set; }
        public string LastUpdateBy { get; set; }
        public bool ApprovedBidder { get; set; }
        public bool IsActive { get; set; }
        public bool Occupant { get; set; }
        public List<Address> Addresses { get; set; }
        public List<Contact> Contacts { get; set; }
        public List<Department> Departments { get; set; }
        public List<Insurance> Insurances { get; set; }
        public DateTimeOffset CreateDate { get; set; }
        public DateTimeOffset LastUpdateDate { get; set; }
    }
}
