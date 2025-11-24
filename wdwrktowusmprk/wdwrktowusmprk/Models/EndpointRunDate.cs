using System;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace wdwrktowusmprk.Models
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