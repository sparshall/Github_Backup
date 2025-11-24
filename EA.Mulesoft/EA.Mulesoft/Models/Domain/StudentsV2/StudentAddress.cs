using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("Addresses", Schema = StudentV2.SCHEMA)]
    public class StudentAddressV2 : BaseModel
    {
        public string SourceSystemIDValue { get; set; }
        public string AddressType { get; set; }
        public IList<StudentAddressUsage> AddressUsage { get; set; }
        public bool PrimaryIndicator { get; set; }
        public string Visibility { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string AddressLine3 { get; set; }
        public string AddressLine4 { get; set; }
        public string AddressLine5 { get; set; }
        public string City { get; set; }
        public string StateProvince { get; set; }
        public string StateProvinceCode { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string CountryCode { get; set; }
        public bool AddressStatus { get; set; }
        public string MailingName { get; set; }
        public string Salutation { get; set; }
        public string AddressEffectiveDate { get; set; }
    }
}
