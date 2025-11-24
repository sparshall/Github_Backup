using System;
using System.Collections.Generic;
using System.Text;

namespace EA.PMWeb.Core.Models.CostCode.svc
{

    public class CostCodeInfo
    {
        public string ClientId { get; set; }
        public IList<CostCodeDetailsInfo> CostCodeDetailsInfo { get; set; }
        public IList<CostCodeLevelsInfo> CostCodeLevelsInfo { get; set; }
        public string ProjectNumber { get; set; }
        public string _ProjectName { get; set; }
    }

    public class CostCodeDetailsInfo
    {
        public string AccountCode { get; set; }
        public string ClientId { get; set; }
        public string CostCode { get; set; }
        public string Description { get; set; }
        public bool Inactive { get; set; }
        public string Notes { get; set; }
        public int SystemId { get; set; }
        public string _AccountDescription { get; set; }
    }

    public class CostCodeLevelsInfo
    {
        public string ClientId { get; set; }
        public IList<CostCodeLevelDetail> CostCodeLevelDetail { get; set; }
        public string Description { get; set; }
        public int SystemId { get; set; }
        public string _LevelNumber { get; set; }
        public int _NumberOfCharacters { get; set; }
    }

    public class CostCodeLevelDetail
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
