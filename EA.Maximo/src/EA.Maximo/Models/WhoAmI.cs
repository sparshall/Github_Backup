using System;
using Newtonsoft.Json;

namespace EA.Maximo.Models
{
    public class WhoAmI
    {
        [JsonProperty("spi:insertSite")]
        public object SpiInsertSite { get; set; }

        [JsonProperty("defaultRepairSite")]
        public object DefaultRepairSite { get; set; }

        [JsonProperty("defaultApplication")]
        public string DefaultApplication { get; set; }

        [JsonProperty("defaultStoreroomSite")]
        public object DefaultStoreroomSite { get; set; }

        [JsonProperty("baseCurrency")]
        public object BaseCurrency { get; set; }

        [JsonProperty("rdf:about")]
        public Uri RdfAbout { get; set; }

        [JsonProperty("loginUserName")]
        public string LoginUserName { get; set; }

        [JsonProperty("langcode")]
        public string Langcode { get; set; }

        [JsonProperty("defaultOrg")]
        public object DefaultOrg { get; set; }

        [JsonProperty("spi:clientHost")]
        public string SpiClientHost { get; set; }

        [JsonProperty("displayyes")]
        public string Displayyes { get; set; }

        [JsonProperty("defaultSite")]
        public object DefaultSite { get; set; }

        [JsonProperty("personId")]
        public string PersonId { get; set; }

        [JsonProperty("insertItemSet")]
        public object InsertItemSet { get; set; }

        [JsonProperty("spi:calendarType")]
        public string SpiCalendarType { get; set; }

        [JsonProperty("defaultRepairFacility")]
        public object DefaultRepairFacility { get; set; }

        [JsonProperty("queryWithSite")]
        public bool QueryWithSite { get; set; }

        [JsonProperty("insertOrg")]
        public object InsertOrg { get; set; }

        [JsonProperty("inactiveSites")]
        public bool InactiveSites { get; set; }

        [JsonProperty("spi:defaultLanguage")]
        public string SpiDefaultLanguage { get; set; }

        [JsonProperty("insertCompanySet")]
        public object InsertCompanySet { get; set; }

        [JsonProperty("spi:defaultLcale")]
        public string SpiDefaultLcale { get; set; }

        [JsonProperty("ibmId")]
        public string IbmId { get; set; }

        [JsonProperty("datetimeformat")]
        public string Datetimeformat { get; set; }

        [JsonProperty("spi:email")]
        public string SpiEmail { get; set; }

        [JsonProperty("spi:clientAddress")]
        public string SpiClientAddress { get; set; }

        [JsonProperty("baseLang")]
        public string BaseLang { get; set; }

        [JsonProperty("spi:defaultTimeZone")]
        public string SpiDefaultTimeZone { get; set; }

        [JsonProperty("dateformat")]
        public string Dateformat { get; set; }

        [JsonProperty("baseCalendar")]
        public string BaseCalendar { get; set; }

        [JsonProperty("spi:isLocalSession")]
        public bool SpiIsLocalSession { get; set; }

        [JsonProperty("displayno")]
        public string Displayno { get; set; }

        [JsonProperty("defaultStoreroom")]
        public string DefaultStoreroom { get; set; }

        [JsonProperty("spi:canUseInactiveSites")]
        public bool SpiCanUseInactiveSites { get; set; }

        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("spi:loginID")]
        public string SpiLoginId { get; set; }

        [JsonProperty("spi:userName")]
        public string SpiUserName { get; set; }
    }
}
