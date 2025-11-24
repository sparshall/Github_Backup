using System;
using System.Linq;
using System.Net.Http;
using System.Web;
using EA.KeyVault;
using EA.Maximo.Configuration;
using EA.Maximo.Models;

namespace EA.Maximo.Factories
{
    public interface IMaximoRequestFactory
    {
        HttpRequestMessage CreateRequestForMXPerson(string personId);
        HttpRequestMessage CreateRequestForMXPerson();
        HttpRequestMessage CreateRequestForMXglcomp(string compvalue);
        HttpRequestMessage CreateRequestForMXglcomp();
        HttpRequestMessage CreateRequestForMXwo(string statusDate, int pageNo);
    }

    public class MaximoRequestFactory : BaseRequestFactory, IMaximoRequestFactory
    {
        public MaximoRequestFactory(ISecretsProvider secretsProvider, MaximoSettings settings)
            : base(secretsProvider, settings)
        {
        }

        public HttpRequestMessage CreateRequestForMXPerson(string personId)
        {
            var path = $"/os/mxperson?lean=1&oslc.select=*&oslc.where=personid=" + "\""+ personId + "\"";
            return CreateRequestForPath($"{path}");
        }

        public HttpRequestMessage CreateRequestForMXPerson()
        {
            var path = $"/os/mxperson?lean=1";
            return CreateRequestForPath($"{path}");
        }

        public HttpRequestMessage CreateRequestForMXglcomp(string compvalue)
        {
            var path = $"/os/mxglcomp?lean=1&oslc.select=*&oslc.where=compvalue=" + "\"" + compvalue + "\"";
            return CreateRequestForPath($"{path}");
        }

        public HttpRequestMessage CreateRequestForMXglcomp()
        {
            var path = $"/os/mxglcomp?lean=1";
            return CreateRequestForPath($"{path}");
        }

        public HttpRequestMessage CreateRequestForMXwo(string statusDate, int pageNo)
        {
            var path = $"/os/mxwo?lean=1&oslc.pageSize=100&pageno="+ pageNo + "&collectioncount=1&oslc.select=*&oslc.where=status=\"CLOSE\" and worktype in [\"B\",\"BF\",\"BP\",\"BV\"] and statusdate>\""+ statusDate + "\"";
            return CreateRequestForPath($"{path}");
        }
    }
}
