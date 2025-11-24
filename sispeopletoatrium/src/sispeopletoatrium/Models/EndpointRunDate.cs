using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sispeopletoatrium.Models
{
    public class EndpointRunDate
    {
        [Key]
        public int Id { get; set; }

        public string CorrelationId { get; set; }

        public string EndpointName { get; set; }

        [Column(TypeName = "datetimeoffset(7)")]
        public DateTimeOffset? LastRunDateTime { get; set; }
    }
}
