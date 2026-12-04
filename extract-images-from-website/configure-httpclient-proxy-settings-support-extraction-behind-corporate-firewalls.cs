// Configure HttpClient with proxy settings to support extraction behind corporate firewalls.

using System;
using System.Net;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;

class ProxyCredentialsHandler : Aspose.Html.Net.MessageHandler
{
    private readonly ICredentials _credentials;

    public ProxyCredentialsHandler(ICredentials credentials)
    {
        _credentials = credentials;
    }

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Credentials = _credentials;
        Next(context);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Create Aspose.HTML configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Get the network service and add the proxy credentials handler
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new ProxyCredentialsHandler(new NetworkCredential("proxyUser", "proxyPassword")));

            // Create a request message for the target URL
            Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage("https://example.com");

            // Load the HTML document using the configured network settings
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(request, configuration))
            {
                // Save the document to a local file
                document.Save("output.html");
                Console.WriteLine("Document saved successfully.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}