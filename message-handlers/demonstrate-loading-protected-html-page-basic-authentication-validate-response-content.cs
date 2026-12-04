// Demonstrate loading a protected HTML page using Basic authentication and validate the response content.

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
        _credential = new NetworkCredential("user", "passwd", "");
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
            // Create configuration and add the authentication handler
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new BasicAuthHandler());

            // Load the protected HTML page
            string url = "https://httpbin.org/basic-auth/user/passwd";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url, configuration))
            {
                string html = document.DocumentElement != null ? document.DocumentElement.OuterHTML : string.Empty;

                // Validate the response content
                if (!string.IsNullOrEmpty(html) && html.Contains("\"authenticated\": true"))
                {
                    Console.WriteLine("Content validated successfully.");
                }
                else
                {
                    Console.WriteLine("Validation failed: expected content not found.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}