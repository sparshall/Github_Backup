using System;
using System.Collections.Generic;
using System.Text;

namespace EA.PMWeb.Core.Models.CostCode.svc
{

    public class CostCodeDetailFullInfo
    {
        public string AccountCode { get; set; }
        public string CostCode { get; set; }
        public IList<CostCodeLevelDetailInfo> CostCodeLevelDetail { get; set; }
        public string Description { get; set; }
        public bool Inactive { get; set; }
        public string Notes { get; set; }
        public int SystemId { get; set; }
        public string _AccountDescription { get; set; }
    }


}
