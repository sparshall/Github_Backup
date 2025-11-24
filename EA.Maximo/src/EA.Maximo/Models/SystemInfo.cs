using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EA.Maximo.Models
{
    public class SystemInfo
    {
        [JsonProperty("rdf:about")]
        public Uri RdfAbout { get; set; }
        public string AppServer { get; set; }
        public Database Database { get; set; }
        public Os Os { get; set; }
        public AppVersion AppVersion { get; set; }
    }

    public class AppVersion
    {
        [JsonProperty("rdfs:member")]
        public IList<RdfsMember> RdfsMember { get; set; }
    }

    public class RdfsMember
    {
        public string SpiVersionKey { get; set; }
    }

    public class Database
    {
        public string DbProductName { get; set; }
        public string DbVersion { get; set; }
        public long DbMajorVersion { get; set; }
        public long DbMinorVersion { get; set; }
    }

    public class Os
    {
        public string OsName { get; set; }
        public string OsVersion { get; set; }
        public string Architecture { get; set; }
        public long AvailableProcessors { get; set; }
    }

}
