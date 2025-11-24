namespace EA.Mulesoft.Extensions
{
    public static class BooleanExtensionMethods
    {
        public static string ToLower(this bool value)
        {
            return value.ToString().ToLowerInvariant();
        }
    }
}
