
namespace EA.Atrium.Services.Person
{
    public class RetrievePersonFlags
    {
            public bool IncludePerson { get; set; }
            public bool IncludeDemographics { get; set; }
            public bool IncludeContactInfo { get; set; }
            public bool IncludeCards { get; set; }
            public bool IncludeAccounts { get; set; }
            public bool IncludeTags { get; set; }
            public bool IncludeLabels { get; set; }
    }
}
