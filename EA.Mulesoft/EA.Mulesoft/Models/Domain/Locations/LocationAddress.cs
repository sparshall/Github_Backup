using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.Locations
{
    [Table("Address", Schema = Location.SCHEMA)]
    public class LocationAddress : BaseModel
    {
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string AddressLine3 { get; set; }
        public string AddressLine4 { get; set; }
        public string AddressLine5 { get; set; }
        public string City { get; set; }
        public string CountryCode { get; set; }
        public string StateProvince { get; set; }
        public string StateProvinceCode { get; set; }
        public string PostalCode { get; set; }
        public string TimeZone { get; set; }
    }
}
