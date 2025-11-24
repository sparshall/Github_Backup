namespace EA.PMWeb.Core.Models.Companies.svc
{
    public class Department
    {
        public int CompanySystemId { get; set; }
        public int SystemId { get; set; }
        public bool Inactive { get; set; }
        public bool Primary { get; set; }
        public string AddressID { get; set; }
        public string AltPhone { get; set; }
        public string Cell { get; set; }
        public string ClientId { get; set; }
        public string DepartmentName { get; set; }
        public string Email { get; set; }
        public string Ext { get; set; }
        public string Fax { get; set; }
        public string Notes { get; set; }
        public string Phone { get; set; }
        public string Type { get; set; }
        public string Website { get; set; }
    }

}
