using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace wdjrnltopmw.Models
{
    
    /// <see also cref="IntegrationContext.SeedJournalSpendCategory(Microsoft.EntityFrameworkCore.ModelBuilder)"/>
    [Table("JournalSpendCategory")]  //Table using the LookupContext
    public class JournalSpendCategory
    {
        [Key]
        [Required, MaxLength(255)]
        public string SpendCategory { get; set; }
        
        [Required, MaxLength(255)]
        public string Description { get; set; }

        [Required, MaxLength(255)]
        public string CostCode { get; set; }

        [Required, MaxLength(10)]
        public string isValidMapping { get; set; }
    }
}
