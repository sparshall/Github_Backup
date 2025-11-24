using System;
using System.Linq;
using System.Runtime.Serialization;

namespace EA.Mulesoft.Models
{
    public enum PersonIdType
    {
        [EnumMember(Value = "Universal_id")]
        UniversalId,
        WUSTLKey,
        [EnumMember(Value = "SIS_id")]
        SISId,
        [EnumMember(Value = "ADIS_id")]
        ADISId,
        [EnumMember(Value = "Credential_id")]
        CredentialId,
        LastName,
        [EnumMember(Value = "Worker_id")]
        WorkerId
    }

    public static class PersonIdTypeExtensions
    {
        public static string GetParameterName(this PersonIdType value)
        {
            var enumType = typeof(PersonIdType);
            var name = Enum.GetName(enumType, value);

            var attribute = ((EnumMemberAttribute[])enumType.GetField(name).GetCustomAttributes(typeof(EnumMemberAttribute), true)).Single();
            if (attribute != null)
            {
                return attribute.Value;
            }
            return value.ToString();
        }
    }
}
