using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sispeopletoatrium.Models
{
    [Table("WorkingAudit", Schema = "dbo")]
    public class WorkingAudit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public int WuPeopleId { get; set; }
        public string ActionsTaken { get; set; }
        public string ValidationMessage { get; set; }
        public string ValidationStatus { get; set; }
        public string CorrelationID { get; set; }
    }

}
