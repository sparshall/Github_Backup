using EA.Email.Validation;
using EA.FileIO;
using EA.FileIO.Attributes;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wdwrktowusmprk.Models
{
    public class WorkerToWUSMParking : Validated
    {
        public WorkerToWUSMParking()
        {
           
            AddValidationRule(() => string.IsNullOrWhiteSpace(LastName), "LastName  is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(FirstName), "FirstName is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(AlternateId), "Universal ID is required.");
            AddValidationRule(() => string.IsNullOrWhiteSpace(LocalId), "Employee Id is required.");
           

        }

        public const char PADDING_CHAR = ' ';

        [PropertyIgnore]
        public int Id { get; set; }
       
        [Display(Name = "FirstName")]
        [ColumnOrder(1)]
        public string? FirstName { get; set; } = string.Empty;
        [Display(Name = "LastName")]
        [ColumnOrder(2)]
        public string? LastName { get; set; } = string.Empty;

        [Display(Name = "MiddleName")]
        [ColumnOrder(3)]
        public string? MiddleName { get; set; }

        [Display(Name = "Suffix")]
        [ColumnOrder(4)]
        public string? Suffix { get; set; }

        [Display(Name = "LocalId")]
        [ColumnOrder(5)]
        public string? LocalId { get; set; } = string.Empty;

        [Display(Name = "PersonType1")]
        [ColumnOrder(6)]
        public string? PersonType1{ get; set; }

        [Display(Name = "PersonType2")]
        [ColumnOrder(7)]
        public string? PersonType2{ get; set; }

        [Display(Name = "AlternateId")]
        [ColumnOrder(8)]
        public string? AlternateId { get; set; } = string.Empty;

        [Display(Name = "DriversLicense")]
        [ColumnOrder(9)]
        public string? DriversLicense { get; set; }

        [Display(Name = "Dl_State")]
        [ColumnOrder(10)]
        public string? Dl_State { get; set; }

        [Display(Name = "DOB")]
        [ColumnOrder(11)]
        public string? DOB { get; set; }

        [Display(Name = "FirstAddress1")]
        [ColumnOrder(12)]
        public string? FirstAddress1 { get; set; }

        [Display(Name = "FirstAddress2")]
        [ColumnOrder(13)]
        public string? FirstAddress2 { get; set; }

        [Display(Name = "FirstCity")]
        [ColumnOrder(14)]
        public string? FirstCity { get; set; }

        [Display(Name = "FirstState")]
        [ColumnOrder(15)]
        public string? FirstState { get; set; }

        [Display(Name = "FirstZip")]
        [ColumnOrder(16)]
        public string? FirstZip { get; set; }
    
        [Display(Name = "MobilePhoneNumber")]
        [ColumnOrder(17)]
        public string? MobilePhoneNumber { get; set; }

        [Display(Name = "HomePhoneNumber")]
        [ColumnOrder(18)]
        public string? HomePhoneNumber { get; set; }

        [Display(Name = "BusinessPhoneNumber")]
        [ColumnOrder(19)]
        public string? BusinessPhoneNumber { get; set; }

        [Display(Name = "BusinessExt")]
        [ColumnOrder(20)]
        public string? BusinessExt { get; set; }

        [Display(Name = "UserDefined1")]
        [ColumnOrder(21)]       
        public string? UserDefined1 { get; set; }

        [Display(Name = "UserDefined2")]
        [ColumnOrder(22)]
        public string? UserDefined2 { get; set; }

        [Display(Name = "UserDefined3")]
        [ColumnOrder(23)]
        public string? UserDefined3 { get; set; }
                
        [Display(Name = "UserDefined4")]
        [ColumnOrder(24)]        
        public string? UserDefined4 { get; set; }
       
        [Display(Name = "UserDefined5")]
        [ColumnOrder(25)]        
        public string? UserDefined5 { get; set; }

        [Display(Name = "Email1")]
        [ColumnOrder(26)]
        public string? Email1 { get; set; }

        [Display(Name = "Email2")]
        [ColumnOrder(27)]
        public string? Email2 { get; set; }

        [Display(Name = "Email3")]
        [ColumnOrder(28)]
        public string? Email3 { get; set; }

        [Display(Name = "PersonStatus1")]
        [ColumnOrder(29)]
        public string? PersonStatus1 { get; set; }
        [PropertyIgnore]
        [Display(Name = "Status")]
        public string? Status { get; set; }

        [PropertyIgnore]
        [Display(Name = "Message")]
        public string? Message { get; set; }

        [PropertyIgnore]
        public override string ObjectIdentifier => $"WuPeopleID: {AlternateId}";

    }
}
