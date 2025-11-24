using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wdjrnltopmw.Models
{
    [Table("JournalWID2RecordNumber")]  //Table using the LookupContext
    public class JournalWID2RecordNumber
    {
        [Key]
        [Required]
        public int JournalRecordNumber { get; set; }
        [Required, MaxLength(255)]
        public string JournalLineWID { get; set; }
        [Required, MaxLength(255)]
        public string JournalNumber { get; set; } // number generated for PMWeb use
    }
}
