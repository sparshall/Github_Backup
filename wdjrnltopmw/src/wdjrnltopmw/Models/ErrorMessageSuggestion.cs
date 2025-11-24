using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace wdjrnltopmw.Models
{
    public class ErrorMessageSuggestion
    {
        [Key]
        public int Id { get; set; }

        public string Message { get; set; }
        public string Suggestion { get; set; }
    }
}
