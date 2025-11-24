using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("ISPWorkTag", Schema = BaseFinancial.SCHEMA)]
    public class ISPWorkTag : WorkTag
    {

    }
}
