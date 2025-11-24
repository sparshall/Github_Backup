using EA.Email.Validation;
using EA.FileIO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace sisstutot2flexdan.Models.T2
{
    public class T2FlexFileFormat : Validated
    {
        public T2FlexFileFormat()
        {

        }

        /// <summary>
        /// hard-coded - value always = 1
        /// </summary>
        [Required]
        [MaxLength(32)]
        [Display(Name = "TYPE")]
        [ColumnOrder(1)]
        public string T2FlexType { get; set; }

        /// <summary>
        /// Tranforms are complex - see table in confluence https://confluence.wustl.edu/display/EnterpriseApplications/INT805+SIS+Student+to+T2+Flex+Danforth
        /// </summary>
        [Display(Name = "SUBCLASSIFICATION")]
        [ColumnOrder(2)]
        public string SubClassification { get; set; }

        /// <summary>
        /// wupeople id
        /// </summary>
        [MaxLength(32)]
        [Display(Name = "PRIMARYID")]
        [ColumnOrder(3)]
        public string PrimaryID { get; set; }

        /// <summary>
        /// empty
        /// </summary>
        [MaxLength(32)]
        [Display(Name = "SECONDARYID")]
        [ColumnOrder(4)]
        public string SecondaryID { get; set; }

        /// <summary>
        /// sis id
        /// </summary>
        [MaxLength(32)]
        [Display(Name = "TERTIARYID")]
        [ColumnOrder(5)]
        public string TertiaryID { get; set; }

        [MaxLength(32)]
        [Display(Name = "FIRSTNAME")]
        [ColumnOrder(6)]
        public string FirstName { get; set; }

        [MaxLength(24)]
        [Display(Name = "MIDDLENAME")]
        [ColumnOrder(7)]
        public string MiddleName { get; set; }

        [MaxLength(32)]
        [Display(Name = "LASTNAME")]
        [ColumnOrder(8)]
        public string LastName { get; set; }

        /// <summary>
        /// Allowable values for T2:
        /// DDS
        /// DVM
        /// III
        /// IV
        /// JR
        /// MD
        /// PHD
        /// SR
        /// VII
        /// ESQ
        /// </summary>
        [Display(Name = "SUFFIX")]
        [ColumnOrder(9)]
        public string Suffix { get; set; }

        /// <summary>
        /// home phone
        /// </summary>
        [MaxLength(20)]
        [Display(Name = "PHONE1")]
        [ColumnOrder(10)]
        public string Phone1 { get; set; }

        /// <summary>
        /// campus phone
        /// </summary>
        [MaxLength(20)]
        [Display(Name = "PHONE2")]
        [ColumnOrder(11)]
        public string Phone2 { get; set; }

        /// <summary>
        /// mobile phone
        /// </summary>
        [MaxLength(20)]
        [Display(Name = "PHONE3")]
        [ColumnOrder(12)]
        public string Phone3 { get; set; }

        /// <summary>
        /// if ADDRESS_TYPE = "WUSTL", the value = address1 + address2
        /// </summary>
        [MaxLength(64)]
        [Display(Name = "ADDRESS_PRIMARYSTREET")]
        [ColumnOrder(13)]
        public string AddressPrimaryStreet { get; set; }

        /// <summary>
        /// If ADDRESS_TYPE = "WUSTL", then value = mailstop, else address 2
        /// Direction at this time is to leave value empty and possibly update with campus box once the student env. is updated more
        /// </summary>
        [MaxLength(64)]
        [Display(Name = "ADDRESS_SECONDARYSTREET")]
        [ColumnOrder(14)]
        public string AddressSecondaryStreet { get; set; }

        [MaxLength(16)]
        [Display(Name = "ADDRESS_SUITEAPARTMENT")]
        [ColumnOrder(15)]
        public string AddressSuiteApartment { get; set; }

        [MaxLength(32)]
        [Display(Name = "ADDRESS_CITY")]
        [ColumnOrder(16)]
        public string AddressCity { get; set; }

        /// <summary>
        /// Should align with typical 2 letter state code
        /// </summary>
        [Display(Name = "ADDRESS_STATE")]
        [ColumnOrder(17)]
        public string AddressState { get; set; }

        [MaxLength(32)]
        [Display(Name = "ADDRESS_POSTALCODE")]
        [ColumnOrder(18)]
        public string AddressPostalCode { get; set; }

        /// <summary>
        /// LEAVE EMPTY
        /// </summary>
        [Display(Name = "ADDRESS_STARTDATE")]
        [ColumnOrder(19)]
        public string AddressStartDate { get; set; }

        /// <summary>
        /// MAIL or WUSTL.  Mail = home/mailling address.  WUSTL = campus address with mail stop code.
        /// </summary>
        [Display(Name = "ADDRESS_TYPE")]
        [ColumnOrder(20)]
        public string AddressType { get; set; }

        /// <summary>
        /// preferably an @wustl.edu address
        /// </summary>
        [MaxLength(128)]
        [Display(Name = "EMAILADDRESS_EMAIL")]
        [ColumnOrder(21)]
        public string EmailAddress { get; set; }

        /// <summary>
        /// LEAVE EMPTY
        /// </summary>
        [MaxLength(128)]
        [Display(Name = "EMAILADDRESS_STARTDATE")]
        [ColumnOrder(22)]
        public string EmailAddressStartDate { get; set; }

        /// <summary>
        /// hard-coded - value always = WUSTL
        /// </summary>
        [Display(Name = "EMAILADDRESS_TYPE")]
        [ColumnOrder(23)]
        public string EmailAddressType { get; set; }

        /// <summary>
        /// (case EnrollmentStatus
        ///  when = "Full-Time" then "FT " 
        ///  when = "Less than Half-Time" then "LH "
        ///  when "Half-Time" then "HT "
        ///  when "Three-Quarters-Time" then "3Q"
        ///  else ""
        ///  ) + 
        ///  + studentTypeName  +
        ///  if (atv_parking_t2flex_stdt_info.isWashUHousing = "Y") then
        ///  " (" + atv_parking_t2flex_stdt_info.Complex + ")"
        /// </summary>
        [MaxLength(64)]
        [Display(Name = "ENT_STATUS")]
        [ColumnOrder(24)]
        public string ENTStatus { get; set; }

        /// <summary>
        /// studentTypeName + " Student" + if (atv_parking_t2flex_stdt_info.isFreshman = "Y") then " (First Year)"
        /// </summary>
        [MaxLength(64)]
        [Display(Name = "ENT_ROLE")]
        [ColumnOrder(25)]
        public string ENTRole { get; set; }

        /// <summary>
        /// if AcademicUnit = "Medicine" then "Med School" else "Danforth" *need to confirm if this is correct
        /// </summary>
        [MaxLength(64)]
        [Display(Name = "ENT_CAMPUS")]
        [ColumnOrder(26)]
        public string ENTCampus { get; set; }

        [PropertyIgnore]
        public override string ObjectIdentifier => $"RecordID: {PrimaryID}, Name: {FirstName} {LastName}";

        [PropertyIgnore]
        [Display(Name = "PrimeDivCode")]
        public string PrimeDivCode { get; set; }

        [PropertyIgnore]
        [Display(Name = "YEARCODE")]
        public string YearCode { get; set; }

        [PropertyIgnore]
        [Display(Name = "SISID")]
        public string SISID { get; set; }

        [PropertyIgnore]
        [Display(Name = "GRADUNDERGRAD")]
        public string GRADUNDERGRAD { get; set; }

        [PropertyIgnore]
        [Display(Name = "ISWASHUHOUSING")]
        public string ISWASHUHOUSING { get; set; }

        [PropertyIgnore]
        [Display(Name = "ISLOFTHOUSING")]
        public string ISLOFTHOUSING { get; set; }

        [PropertyIgnore]
        [Display(Name = "COMPLEXNAME")]
        public string COMPLEXNAME { get; set; }

        [PropertyIgnore]
        [Display(Name = "ISFRESHMAN")]
        public string ISFRESHMAN { get; set; }

        [PropertyIgnore]
        [NotMapped]
        public new IList<ValidationError> Errors
        {
            get { return base.Errors; }
        }

    }
}
