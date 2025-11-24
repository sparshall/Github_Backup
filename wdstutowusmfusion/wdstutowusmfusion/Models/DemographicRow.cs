using CsvHelper.Configuration.Attributes;
using System.ComponentModel.DataAnnotations;

namespace wdstutowusmfusion.Models
{
    public class DemographicRow
    {
        [StringLength(2000)]
        public string? PreferredFirstName { get; set; }
        [StringLength(2000)]
        public string? PreferredLastName { get; set; }

        [StringLength(2000)]
        public string? static_id { get; set; }
        [Key]
        [StringLength(2000)]
        public string? dynamic_id { get; set; }


        [StringLength(2000)]
        public string? academic_year { get; set; }
        

        [StringLength(2000)]
        public string? date_of_birth { get; set; }
        [StringLength(2000)]
        public string? email { get; set; }
        [StringLength(2000)]
        public string? ldap_username { get; set; }


        [StringLength(2000)]
        public string? membership_type { get; set; }

        [StringLength(2000)]
        public string? phone_number { get; set; }

        [StringLength(2000)]
        public string? program_information { get; set; }


        [StringLength(2000)]
        public string? membership_st_date { get; set; }
        [StringLength(2000)]
        public string? membership_end_date  { get; set; }
        
        
        [StringLength(2000)]
        public string? HealthFeePayment { get; set; }
    }
}
