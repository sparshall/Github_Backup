using EA.Email.Attributes;
using EA.Email.Validation;
using IdentityServer4.Extensions;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sispeopletoatrium.Models
{
    [Table("WorkingSet", Schema = "dbo")]
    public class WorkingSet : Validated
    {
        public enum Statuses { Unknown, Invalid, Ready, Processed, Partial, Failed };


        /// <summary>
        /// add validations for this model object
        /// </summary>
        private void AddValidations()
        {

            AddValidationRule(() => atmp_wupid < 1, "atmp_wupid is required to be greater than zero.", ValidationSeverity.Error);
            AddValidationRule(() => string.IsNullOrEmpty(atmp_atrium_flag), "the field atmp_atrium_flag is required", ValidationSeverity.Error);
            AddValidationRule(() => string.IsNullOrEmpty(atmp_primary_role) || (atmp_primary_role.ToUpperInvariant() != "STUDENT" && atmp_primary_role.ToUpperInvariant() != "FACULTY" && atmp_primary_role.ToUpperInvariant() != "STAFF"), "the person's primary role of student, staff or faculity is required", ValidationSeverity.Error);

            AddValidationRule(() => string.IsNullOrEmpty(atmp_s_resident_adv) || (atmp_s_resident_adv.ToUpperInvariant() != "Y" && atmp_s_resident_adv.ToUpperInvariant() != "N"), "The resident advisor flag is required and must be Y or N", ValidationSeverity.Error);
            AddValidationRule(() => string.IsNullOrEmpty(atmp_s_gradsenior) || (atmp_s_gradsenior.ToUpperInvariant() != "Y" && atmp_s_gradsenior.ToUpperInvariant() != "N"), "The graduating senior flag is required and must be Y or N", ValidationSeverity.Error);
            AddValidationRule(() => string.IsNullOrEmpty(atmp_s_billstudent_allowed) || (atmp_s_billstudent_allowed.ToUpperInvariant() != "Y" && atmp_s_billstudent_allowed.ToUpperInvariant() != "N"), "The bill to student allowed flag is required and must be Y or N", ValidationSeverity.Error);
            AddValidationRule(() => ((atmp_primary_role.ToUpperInvariant() == "STAFF" || atmp_primary_role == "FACULTY" ) && string.IsNullOrEmpty(atmp_emplid)), "the worker's Employee Id is required", ValidationSeverity.Error);

            AddValidationRule(() => string.IsNullOrEmpty(atmp_e_payrolldeduct_allow) || (atmp_e_payrolldeduct_allow.ToUpperInvariant() != "Y" && atmp_e_payrolldeduct_allow.ToUpperInvariant() != "N"), "The payroll deduct flag is required and must be Y or N", ValidationSeverity.Error);
            AddValidationRule(() => (atmp_primary_role.ToUpperInvariant() == "STUDENT" && string.IsNullOrEmpty( atmp_sisid )), "the Student's SIS Id is required", ValidationSeverity.Error);

        }

        /// <summary>
        /// default constructor for EF
        /// </summary>
        public WorkingSet() 
        {
            // add validations
            AddValidations();
        }

        /// <summary>
        /// construct from our delta
        /// </summary>
        /// <param name="sisPerson"></param>
        public WorkingSet(SISPerson sisPerson)
        {
            ValidationMessage = string.Empty;
            ValidationStatus = Statuses.Unknown.ToString();
            atmp_wupid = sisPerson.atmp_wupid;
            atmp_last_data_chg_dt = sisPerson.atmp_last_data_chg_dt;
            atmp_last_load_dt = sisPerson.atmp_last_load_dt;
            atmp_override = sisPerson.atmp_override;
            atmp_active = sisPerson.atmp_active;
            atmp_load_flag = sisPerson.atmp_load_flag;
            atmp_atrium_flag = sisPerson.atmp_atrium_flag;
            atmp_orig_dt = sisPerson.atmp_orig_dt;
            atmp_maint_dt = sisPerson.atmp_maint_dt;
            atmp_inactive_dt = sisPerson.atmp_inactive_dt;
            atmp_grace_start_dt = sisPerson.atmp_grace_start_dt;
            atmp_comment = sisPerson.atmp_comment;
            atmp_badgeid = sisPerson.atmp_badgeid;
            atmp_sisid = sisPerson.atmp_sisid;
            atmp_emplid = sisPerson.atmp_emplid;
            atmp_cardstatus = sisPerson.atmp_cardstatus;
            atmp_personstatus = sisPerson.atmp_personstatus;
            atmp_hasmanybadges = sisPerson.atmp_hasmanybadges;
            atmp_hasmanybadgeslist = sisPerson.atmp_hasmanybadgeslist;
            atmp_fname = sisPerson.atmp_fname;
            atmp_lname = sisPerson.atmp_lname;
            atmp_middlename = sisPerson.atmp_middlename;
            atmp_preferedname = sisPerson.atmp_preferedname;
            atmp_suffixname = sisPerson.atmp_suffixname;
            atmp_titlename = sisPerson.atmp_titlename;
            atmp_email_addr = sisPerson.atmp_email_addr;
            atmp_primary_role = sisPerson.atmp_primary_role;
            atmp_campus = sisPerson.atmp_campus;
            atmp_s_student_status = sisPerson.atmp_s_student_status;
            atmp_s_resident_adv = sisPerson.atmp_s_resident_adv;
            atmp_s_gradsenior = sisPerson.atmp_s_gradsenior;
            atmp_s_billstudent_allowed = sisPerson.atmp_s_billstudent_allowed;
            atmp_e_hcm_status = sisPerson.atmp_e_hcm_status;
            atmp_e_payrollcycle = sisPerson.atmp_e_payrollcycle;
            atmp_e_payrolldeduct_allow = sisPerson.atmp_e_payrolldeduct_allow;
            atmp_e_worker_status = sisPerson.atmp_e_worker_status;

            // add validations
            AddValidations();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int atmp_wupid { get; set; }

        public string ValidationMessage { get; set; }
        public string ValidationStatus { get; set; }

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

        [PropertyIgnore]
        public override string ObjectIdentifier => $"atmp_wupid: {atmp_wupid} ";
    }

}
