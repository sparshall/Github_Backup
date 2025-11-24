using System.ComponentModel.DataAnnotations;
namespace cardprodqueuetosisbmtable.Models
{
    public class ProcessedObject
    {
        [Key] public int Id { get; set; }
        public string CardId { get; set; } = string.Empty;
        public DateTime RequestTimestamp { get; set; } = DateTime.Now;
        public DateTime ProcessedTimestamp { get; set; } = DateTime.Now;
    }
}