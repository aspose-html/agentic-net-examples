// Demonstrate loading a protected HTML page using Kerberos authentication and validate the response content.

using System;
using System.Net;
using Aspose.Html;
using Aspose.Html.Net;

class KerberosHandler : Aspose.Html.Net.MessageHandler
{
    private readonly NetworkCredential _credential;

    public KerberosHandler()
    {
        _credential = new NetworkCredential("username", "password", "DOMAIN");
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
            // Create configuration and add Kerberos authentication handler
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new KerberosHandler());

            // Load the protected HTML page
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("http://example.com/protected", configuration))
            {
                string html = document.DocumentElement != null ? document.DocumentElement.OuterHTML : string.Empty;

                // Validate the response content
                if (!string.IsNullOrEmpty(html) && html.Contains("Welcome"))
                {
                    Console.WriteLine("Page loaded successfully and validation passed.");
                }
                else
                {
                    Console.WriteLine("Page loaded but validation failed.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}