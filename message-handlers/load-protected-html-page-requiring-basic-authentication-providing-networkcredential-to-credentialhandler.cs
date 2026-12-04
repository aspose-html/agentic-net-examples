// Load a protected HTML page requiring Basic authentication by providing NetworkCredential to CredentialHandler.

using System;
using System.Net;
using Aspose.Html.Net;
using Aspose.Html.Services;
using Aspose.Html;

class BasicAuthHandler : Aspose.Html.Net.MessageHandler
{
    private readonly NetworkCredential _credential;

    public BasicAuthHandler()
    {
        _credential = new NetworkCredential("user", "password", "");
    }

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Credentials = _credential;
        Next(context);
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new BasicAuthHandler());

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("https://example.com/protected", configuration))
            {
                string html = document.DocumentElement != null ? document.DocumentElement.OuterHTML : string.Empty;
                Console.WriteLine("Loaded HTML length: " + html.Length);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}