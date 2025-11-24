using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("JournalEntryLineCompany", Schema = BaseFinancial.SCHEMA)]
    public class JournalEntryLineCompany
    {
        /// <summary>
        /// The response model's use of "Id" is confusing for database queries because it's not a unique key.
        /// Specify this property as the "Id" column (PK) and change the name of the model's "Id" property to
        /// "CompanyId" for clarity in the database but leave the model intact for API and C# operations.
        /// </summary>
        [Key]
        [Column("Id")]
        public int Key { get; set; }

        /// <summary>
        /// Renamed property for clarity in the database, as compared to the API response model.
        /// </summary>
        [Column("CompanyId")]
        public string Id { get; set; }

        public string IdType { get; set; }
    }
}
