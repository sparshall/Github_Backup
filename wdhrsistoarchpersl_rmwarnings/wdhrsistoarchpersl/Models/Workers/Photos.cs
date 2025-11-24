using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("Photos", Schema = Worker.SCHEMA)]
    public class Photos : BaseModel
    {
        public IList<SourcePhotograph> SourcedPhotographs { get; set; }
    }
}