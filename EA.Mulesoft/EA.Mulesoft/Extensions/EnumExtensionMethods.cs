using System;
using System.Linq;
using System.Runtime.Serialization;

namespace EA.Mulesoft.Extensions
{
    public static class EnumExtensionMethods
    {
        public static string FromEnumMember<T>(this T memberValue)
            where T : Enum
        {
            var memberInfo = typeof(T).GetMember(memberValue.ToString());
            if (memberInfo?.Any() == true)
            {
                var attributes = memberInfo[0]?.GetCustomAttributes(typeof(EnumMemberAttribute), true);
                if (attributes?.Any() == true)
                {
                    var attribute = (EnumMemberAttribute)attributes.First();
                    return attribute.Value;
                }
            }

            return memberValue.ToString();
        }
    }
}
