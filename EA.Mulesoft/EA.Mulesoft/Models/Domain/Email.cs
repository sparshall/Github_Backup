namespace EA.Mulesoft.Models.Domain
{
    public class Email : BaseModel
    {
        public string EmailAddress { get; set; }

        public string EmailComment { get; set; }

        public string EmailType { get; set; }

        public bool? PrimaryIndicator { get; set; } = false;

        public bool? PublicIndicator { get; set; } = false;
    }
}