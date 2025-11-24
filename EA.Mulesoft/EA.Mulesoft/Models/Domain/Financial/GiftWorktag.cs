using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EA.Mulesoft.Models.Domain.Financial
{
    [Table("GiftWorktags", Schema = BaseFinancial.SCHEMA)]
    public class GiftWorktag : WorkTag
    {
        public string WorktagTypeDesc { get; set; }

        public string WorktagIdType { get; set; }

        public RelatedWorktagItem Default { get; set; }

        public IList<RelatedWorktagItem> AllowedList { get; set; } = new List<RelatedWorktagItem>();

        public bool? RequiredOnTransaction { get; set; }

        public bool? RequiredOnTransactionForValidation { get; set; }
    }
}
