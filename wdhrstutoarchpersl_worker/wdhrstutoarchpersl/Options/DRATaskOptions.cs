namespace wdhrstutoarchpersl.Options
{
    public sealed class DRATaskOptions
    {
        public string TaskDescription { get; set; } = String.Empty;
        public string TaskID { get; set; } = String.Empty ;
        public int RunTaskStatusDelay { get; set; } = 0;
        public string Environment { get; set; } = String.Empty ;
        public string Message { get; set; } = String.Empty ;
        public string AssignmentGroup { get; set; } = String.Empty ;      

        public int WorkerRequestBatchSize { get; set; } = 1000;

        public int StudentRequestBatchSize { get; set; } = 500;

    }
}