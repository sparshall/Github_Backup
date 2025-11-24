using System;
using System.Data;
using Microsoft.SqlServer.Server;
using System.Data.SqlTypes;
using System.IO;
using System.Net;
using System.Text;

public class CardProduction
{
    [Microsoft.SqlServer.Server.SqlProcedure]
    public static void PublishCredentialsIssued(string cardId)
    {
        var address = "https://svfbadgemaster.azurewebsites.net/api/CardProductionPublishCredentialsIssued?code=qn0MJUg8VuGzMsYRlRI9vicHlKLlm6l_D7pKI5ajFfPnAzFuKjQk6w==&cardId=" + cardId;
        SqlContext.Pipe.Send(address + Environment.NewLine);

        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(address);
        request.ContentType = "application/text; charset=utf-8";
        request.Method = "POST";
        using (var streamWriter = new StreamWriter(request.GetRequestStream()))
        {
            streamWriter.Write("");
            streamWriter.Flush();
        }
        var httpResponse = (HttpWebResponse)request.GetResponse();
    }
}