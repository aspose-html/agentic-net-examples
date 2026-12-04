// Add a handler that strips query strings from URLs before they are passed to the network service.

using System;

public class QueryStringStripHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        string cleanUrl = context.Request.RequestUri.Protocol + "//" + context.Request.RequestUri.Host + context.Request.RequestUri.Pathname;
        context.Request.RequestUri = new Aspose.Html.Url(cleanUrl);
        Next(context);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            using (Aspose.Html.Configuration configuration = new Aspose.Html.Configuration())
            {
                Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
                network.MessageHandlers.Add(new QueryStringStripHandler());

                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("https://example.com?test=123", configuration))
                {
                    document.Save("output.html");
                    Console.WriteLine("Document saved to output.html");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}