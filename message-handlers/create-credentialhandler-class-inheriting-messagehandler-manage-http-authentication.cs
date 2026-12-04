// Create a CredentialHandler class inheriting from MessageHandler to manage HTTP authentication.

using System;
using System.Net;
using Aspose.Html.Net;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html;

class CredentialHandler : Aspose.Html.Net.MessageHandler
{
    private readonly ICredentials _credentials;

    public CredentialHandler(ICredentials credentials)
    {
        _credentials = credentials;
    }

    public override void Invoke(INetworkOperationContext context)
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
            // Create configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Get network service and add the credential handler
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new CredentialHandler(new NetworkCredential("username", "password")));

            // Create a request message
            Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage("https://example.com");

            // Load the HTML document using the request and configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(request, configuration))
            {
                // Output the document title
                Console.WriteLine("Document Title: " + document.Title);
            }

            // Dispose configuration
            configuration.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}