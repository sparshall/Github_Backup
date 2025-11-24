using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Models.Domain.StudentsV2
{
    [Table("FluentLanguages", Schema = StudentV2.SCHEMA)]
    public class StudentFluentLanguages : BaseModel
    {
        [JsonProperty("Language_id")]
        public string LanguageId { get; set; }
        public string Language { get; set; }
    }
}
