namespace EA.PMWeb.Core
{
    public interface IPMWebExecutionOptions
    {
        int ExecutionTimeoutInSeconds { get; set; }
    }
    public class PMWebExecutionOptions : IPMWebExecutionOptions
    {
        public int ExecutionTimeoutInSeconds { get; set; }
    }
}