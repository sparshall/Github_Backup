using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhysOps.Data.BadgeMasterReplica
{
    [Table("BadgeMaster", Schema = "dbo")]
    public class BadgeMasterReplicaTable
    {
        // not the key... 
        public int IdentNo { get; set; }

        [Key]
        public string CardId { get; set; } = string.Empty;

        public int? WuPeopleId { get; set; }

        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public int LostCardCode { get; set; }
        public DateTime CardCreateDate { get; set; } = DateTime.MinValue;

    }

}
