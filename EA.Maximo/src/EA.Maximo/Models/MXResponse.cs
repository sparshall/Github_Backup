
namespace EA.Maximo.Models
{
    public class MXResponse
    {
        public Error Error { get; set; }
        public bool IsSuccess { get; set; }
    }

    public class Error
    {
        public string message { get; set; }
        public string statusCode { get; set; }
        public object correlationid { get; set; }
        public string errorattrname { get; set; }
        public string reasonCode { get; set; }
        public string errorobjpath { get; set; }
        public Extendederror extendedError { get; set; }
    }

    public class Extendederror
    {
        public Moreinfo moreInfo { get; set; }
    }

    public class Moreinfo
    {
        public string href { get; set; }
    }

}
