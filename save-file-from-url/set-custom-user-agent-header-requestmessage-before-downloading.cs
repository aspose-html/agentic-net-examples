// Set custom User-Agent header in RequestMessage before downloading.

using System;
using Aspose.Html.Net;
using Aspose.Html.Services;
using Aspose.Html;

class UserAgentHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Headers["User-Agent"] = "MyCustomUserAgent/1.0";
        Next(context);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com";

            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new UserAgentHandler());

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url, "", configuration))
            {
                Console.WriteLine("Document title: " + document.Title);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}