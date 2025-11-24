using System;

namespace EA.Atrium.Model.Person
{
    /// <summary>
    /// person information 
    /// </summary>
    public class AtriumPersonInformation
    {
        public string PreferredName { get; set; }
        public string FirstName { get; set; }
        public string MiddleInit { get; set; }
        public string LastName { get; set; }
        public string Prefix { get; set; }
        public string Suffix { get; set; }

        public int StatusId { get; set; }
        public string Status { get; set; }

        public string Timezone { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime? DeactivationDate { get; set; }
        //        public object photo_update { get; set; }
        public DateTime? DateOfCardIssuance { get; set; }
    }
}
