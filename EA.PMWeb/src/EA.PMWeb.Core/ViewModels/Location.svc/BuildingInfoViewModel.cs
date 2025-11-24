using System;

namespace EA.PMWeb.Core.ViewModels.Location.svc
{
    public class BuildingInfoViewModel
    {
        public decimal ActualGrossArea { get; set; }
        public decimal ActualRentable { get; set; }
        public decimal ActualUsable { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string BarCode { get; set; }
        public string BeginDirection { get; set; }
        public string City { get; set; }
        public string ClientId { get; set; }
        public string Code { get; set; }
        public string ComponentType { get; set; }
        public string Condition { get; set; }
        public DateTime? ConditionDate { get; set; }
        public string Country { get; set; }
        public string EndDirection { get; set; }
        public string Fax { get; set; }
        public string GoogleAddress { get; set; }
        public DateTime? InServiceDate { get; set; }
        public bool IsActive { get; set; }
        public double Length { get; set; }
        public string LengthUom { get; set; }
        public double LinearArea { get; set; }
        public string LinearAreaUOM { get; set; }
        public string LinearBegin { get; set; }
        public string LinearEnd { get; set; }
        public string LocationId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public double ServiceInterval { get; set; }
        public string State { get; set; }
        public string Status { get; set; }
        public int SystemID { get; set; }
        public string Type { get; set; }
        public string Zip { get; set; }
        public string _ComponentOf { get; set; }
        public DateTime? _CreateDate { get; set; }
        public string _LastUpdateBy { get; set; }
        public DateTime? _LastUpdateDate { get; set; }
        public double _LinkedGrossArea { get; set; }
        public double _LinkedRentable { get; set; }
        public double _LinkedUsable { get; set; }
        public string _LocationName { get; set; }
        public string _OperatingProjectName { get; set; }
        public string _OperatingProjectNumber { get; set; }
    }
}
