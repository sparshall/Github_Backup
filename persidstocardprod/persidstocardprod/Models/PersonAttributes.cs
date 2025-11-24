using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace persidstocardprod.Models
{
    [Table("bgt_person_attributes")]
    public class PersonAttributes
    {
        public PersonAttributes() { }

        /// <summary>
        /// clone a person attribute, without the student id
        /// </summary>
        /// <param name="personAttributes"></param>
        public PersonAttributes( PersonAttributesWithStudentId personAttributes)
        {
            pat_id_no = personAttributes.pat_id_no;
            pat_uid = personAttributes.pat_uid;
            pat_create_dt = personAttributes.pat_create_dt;
            pat_is_curr_stdt = personAttributes.pat_is_curr_stdt;
            pat_is_curr_empl = personAttributes.pat_is_curr_empl;
            pat_stdt_prime_div = personAttributes.pat_stdt_prime_div;
            pat_enroll_status = personAttributes.pat_enroll_status;
            pat_is_ac_stdt_eligible = personAttributes.pat_is_ac_stdt_eligible;
            pat_primary_role = personAttributes.pat_primary_role;
            pat_is_eliot = personAttributes.pat_is_eliot;
    }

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

    }
}
