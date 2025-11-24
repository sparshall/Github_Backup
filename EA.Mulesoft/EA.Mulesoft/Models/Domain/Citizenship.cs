namespace EA.Mulesoft.Models.Domain
{
    public class Citizenship : BaseModel
    {
        public string CitizenshipStatus { get; set; }

        public string CitizenshipStatusCode { get; set; }

        public string CitizenshipCountry { get; set; }

        public string CitizenshipCountryCode { get; set; }
    }
}
