using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sispeopletoatrium.Models
{
    [Table("atrmt_people", Schema = "dbo")]
    public class SISPerson
    {
        [Key]
        public int atmp_wupid { get; set; }
        public DateTime? atmp_last_data_chg_dt { get; set; }
        public DateTime? atmp_last_load_dt { get; set; }

        public string atmp_override { get; set; }
        public string atmp_active { get; set; }
        public string atmp_load_flag { get; set; }
        public string atmp_atrium_flag { get; set; }

        public DateTime? atmp_orig_dt { get; set; }
        public DateTime? atmp_maint_dt { get; set; }
        public DateTime? atmp_inactive_dt { get; set; }
        public DateTime? atmp_grace_start_dt { get; set; }
        public string atmp_comment { get; set; }

        public string atmp_badgeid { get; set; }
        public string atmp_sisid { get; set; }
        public string atmp_emplid { get; set; }
        public string atmp_cardstatus { get; set; }
        public string atmp_personstatus { get; set; }
        public string atmp_hasmanybadges { get; set; }
        public string atmp_hasmanybadgeslist { get; set; }

        public string atmp_fname { get; set; }
        public string atmp_lname { get; set; }
        public string atmp_middlename { get; set; }
        public string atmp_preferedname { get; set; }
        public string atmp_suffixname { get; set; }
        public string atmp_titlename { get; set; }

        public string atmp_email_addr { get; set; }

        public string atmp_primary_role { get; set; }
        public string atmp_campus { get; set; }

        public string atmp_s_student_status { get; set; }
        public string atmp_s_resident_adv { get; set; }
        public string atmp_s_gradsenior { get; set; }

        public string atmp_s_billstudent_allowed { get; set; }

        public string atmp_e_hcm_status { get; set; }
        public string atmp_e_payrollcycle { get; set; }
        public string atmp_e_payrolldeduct_allow { get; set; }
        public string atmp_e_worker_status { get; set; }

    }

}
