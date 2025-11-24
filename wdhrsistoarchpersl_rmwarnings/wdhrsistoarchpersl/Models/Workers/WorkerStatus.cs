using System.Runtime.Serialization;

namespace EA.Mulesoft.Models.Domain.Workers
{
    public enum WorkerStatus
    {
        [EnumMember(Value = "all")]
        All,
        [EnumMember(Value = "active")]
        Active,
        [EnumMember(Value = "inactive")]
        Inactive,
        [EnumMember(Value = "removed")]
        Removed,
        [EnumMember(Value = "rescinded")]
        Rescinded,
        [EnumMember(Value = "retired")]
        Retired,
        [EnumMember(Value = "terminated")]
        Terminated
    }
}
