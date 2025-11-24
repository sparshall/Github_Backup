using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("SocialMedia", Schema = Worker.SCHEMA)]
    public class WorkerSocialMedia : SocialMedia
    {
    }
}
