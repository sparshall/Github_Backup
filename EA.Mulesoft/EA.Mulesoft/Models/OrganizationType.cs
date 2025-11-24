using System.Runtime.Serialization;

namespace EA.Mulesoft.Models
{
    public enum OrganizationType
    {
        [EnumMember(Value = "Academic_Unit")]
        AcademicUnit,
        [EnumMember(Value = "Academic_Unit_Hierarchy")]
        AcademicUnitHierarchy,
        Assignee,
        [EnumMember(Value = "Assignee_Hierarchy")]
        AssigneeHierarchy,
        [EnumMember(Value = "Business_Unit")]
        BusinessUnit,
        [EnumMember(Value = "Business_Unit_Hierarchy")]
        BusinessUnitHierarchy,
        Committee,
        Company,
        [EnumMember(Value = "Company_Hierarchy")]
        CompanyHierarchy,
        [EnumMember(Value = "Cost_Center")]
        CostCenter,
        [EnumMember(Value = "Cost_Center_Hierarchy")]
        CostCenterHierarchy,
        [EnumMember(Value = "DV0027")]
        DebtVehicle,
        [EnumMember(Value = "Debt_Vehicle_Hierarchy")]
        DebtVehicleHierarchy,
        [EnumMember(Value = "External_Payroll_Company")]
        ExternalPayrollCompany,
        [EnumMember(Value = "External_Payroll_System")]
        ExternalPayrollSystem,
        Function,
        [EnumMember(Value = "Function_Hierarchy")]
        FunctionHierarchy,
        Fund,
        [EnumMember(Value = "Fund_Hierarchy")]
        FundHierarchy,
        Gift,
        [EnumMember(Value = "Gift_Hierarchy")]
        GiftHierarchy,
        [EnumMember(Value = "ORGANIZATION_TYPE-6-52")]
        GraduateStudent,
        Grant,
        [EnumMember(Value = "Grant_Hierarchy")]
        GrantHierarchy,
        Location,
        [EnumMember(Value = "Location_Hierarchy")]
        LocationHierarchy,
        Matrix,
        [EnumMember(Value = "NACUBO_Function")]
        NACUBOFunction,
        [EnumMember(Value = "Non-Carryforward")]
        NonCarryForward,
        [EnumMember(Value = "Non-Carryforward_Hierarchy")]
        NonCarryForwardHierarchy,
        [EnumMember(Value = "Pay_Group")]
        PayGroup,
        [EnumMember(Value = "Payroll_Company")]
        PayrollCompany,
        Program,
        [EnumMember(Value = "Program_Hierarchy")]
        ProgramHierarchy,
        Project,
        [EnumMember(Value = "Project_Hierarchy")]
        ProjectHierarchy,
        Region,
        [EnumMember(Value = "Region_Hierarchy")]
        RegionHierarchy,
        [EnumMember(Value = "Resource_Pool")]
        ResourcePool,
        [EnumMember(Value = "Resource_Pool_Hierarchy")]
        ResourcePoolHierarchy,
        [EnumMember(Value = "Respirator_Administration")]
        RespiratorAdministration,
        Retiree,
        Supervisory,
        Team,
        [EnumMember(Value = "ORGANIZATION_TYPE-6-49")]
        TimeClockGroup,
        Workteam
    }
}
