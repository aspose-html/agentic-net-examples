// Load an HTML document from a URL with authentication headers, and ensure the request succeeds with proper credentials.

using System;
using System.Net;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;

class BasicAuthHandler : Aspose.Html.Net.MessageHandler
{
    private readonly NetworkCredential _credential;

    public BasicAuthHandler()
    {
        // Replace with actual username, password, and domain if needed
        _credential = new NetworkCredential("user", "password", "domain");
    }

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Credentials = _credential;
        Next(context);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration and attach the authentication handler
            var configuration = new Aspose.Html.Configuration();
            var network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new BasicAuthHandler());

            // URL that requires authentication
            string url = "https://example.com/protected";

            // Load the HTML document using the configuration with credentials
            using (var document = new Aspose.Html.HTMLDocument(url, configuration))
            {
                string html = document.DocumentElement != null ? document.DocumentElement.OuterHTML : string.Empty;

                if (!string.IsNullOrEmpty(html))
                {
                    Console.WriteLine("Document loaded successfully. Length: " + html.Length);
                }
                else
                {
                    Console.WriteLine("Document loaded but content is empty.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}