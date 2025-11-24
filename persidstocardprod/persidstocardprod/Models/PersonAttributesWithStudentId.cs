using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace persidstocardprod.Models
{
    public class PersonAttributesWithStudentId
    {
        [Key]
        public int pat_id_no { get; set; }
        public int pat_uid { get; set; }
        public DateTime? pat_create_dt { get; set; }
        public string? pat_is_curr_stdt { get; set; } = "N";
        public string? pat_is_curr_empl { get; set; } = "N"; //Y or N
        public string? pat_stdt_prime_div { get; set; } = null;
        public string? pat_enroll_status { get; set; } = null;
        public string? pat_is_ac_stdt_eligible { get; set; } = "N";
        public string? pat_primary_role { get; set; } = string.Empty;
        public string? pat_is_eliot { get; set; } = "N";

        public string? StudentId { get; set; } = string.Empty;

    }
}
