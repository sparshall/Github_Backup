using System;

namespace EA.PMWeb.Core.ViewModels.Location.svc
{
    public class FloorInfoViewModel
    {
        public double ActualGrossArea { get; set; }
        public double ActualRentable { get; set; }
        public double ActualUsable { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Barcode { get; set; }
        public string BeginDirection { get; set; }
        public string BuildingID { get; set; }
        public string City { get; set; }
        public string ClientId { get; set; }
        public string ComponentType { get; set; }
        public string Condition { get; set; }
        public DateTime? ConditionDate { get; set; }
        public string Country { get; set; }
        public string EndDirection { get; set; }
        public string Fax { get; set; }
        public string FloorID { get; set; }
        public string FloorName { get; set; }
        public string GoogleAddress { get; set; }
        public DateTime? InServiceDate { get; set; }
        public double Length { get; set; }
        public string LengthUOM { get; set; }
        public double LinearArea { get; set; }
        public string LinearAreaUOM { get; set; }
        public string LinearBegin { get; set; }
        public string LinearEnd { get; set; }
        public string LocationID { get; set; }
        public string Phone { get; set; }
        public double ServiceInterval { get; set; }
        public string StateKey { get; set; }
        public string Status { get; set; }
        public int SystemId { get; set; }
        public string Zip { get; set; }
        public string _BuildingName { get; set; }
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
