using System;
using System.Data;
using Microsoft.SqlServer.Server;
using System.Data.SqlTypes;
using System.IO;
using System.Net;
using System.Text;

public class BadgeMasterReplication
{
    [Microsoft.SqlServer.Server.SqlProcedure]
    public static void InvokeDRAEndpoint(string address, string cardId)
    {
        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(address);
        request.ContentType = "application/json; charset=utf-8";
        //		request.Accept = "application/json; charset=utf-8";
        request.Accept = "*/*";
        request.Headers.Add("X-Correlation-ID", Guid.NewGuid().ToString());
        request.Method = "POST";
        string requestBody = " { \"cardId\": \"" + cardId + "\" } ";
        SqlContext.Pipe.Send("posting '" + requestBody + "' to " + address + Environment.NewLine);

        using (var streamWriter = new StreamWriter(request.GetRequestStream()))
        {
            streamWriter.Write(requestBody);
            //            streamWriter.Flush();
        }
        using (var httpResponse = (HttpWebResponse)request.GetResponse())
        {
            using (var stream = httpResponse.GetResponseStream())
            {
                using (var reader = new StreamReader(stream))
                {
                    var responseString = reader.ReadToEnd();
                    SqlContext.Pipe.Send("received '" + responseString + "' from request '" + requestBody + "'." + Environment.NewLine);

                }
            }
        }
    }
}