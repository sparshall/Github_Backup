using System;
using System.Collections.Generic;
using System.Text;

namespace EA.PMWeb.Core.ViewModels.CostCode.svc
{
    public class CostCodeLevelDetailInfoViewModel
    {
        public string AccountCode { get; set; }
        public string ClientId { get; set; }
        public int CostCodeLevelSystemId { get; set; }
        public string Description { get; set; }
        public string ID { get; set; }
        public int SystemId { get; set; }
        public string Text1 { get; set; }
        public string Text2 { get; set; }
        public string _AccountDescription { get; set; }
        public int _Level { get; set; }
    }
}
