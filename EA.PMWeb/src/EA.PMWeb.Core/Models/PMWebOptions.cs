namespace EA.PMWeb.Core.Models
{
    public class PMWebOptions
    {
        public string PMWebBaseUrl { get; set; }
        public string ApiVaultKey { get; set; }
        public string PMWebAuthKey { get; set; }
        public int ExecutionTimeOutInSeconds { get; set; }
    }
}