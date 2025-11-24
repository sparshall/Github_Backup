using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Workers
{
    [Table("UserRole", Schema = Worker.SCHEMA)]
    public class UserRole : BaseModel
    {
        public string Role { get; set; }

        public bool? PrimaryRoleIndicator { get; set; }
        public string WorkerId { get; set; }
        public Worker Worker { get; set; }  
    }
}