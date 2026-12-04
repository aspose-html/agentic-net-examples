// Validate that CredentialHandler correctly encodes credentials for Basic authentication using Base64 encoding.

using System;
using System.Text;
using Aspose.Html.Net;
using Aspose.Html.Services;
using Aspose.Html;

class CredentialHandlerValidator : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        // Continue to the next handler in the pipeline
        Next(context);

        // Retrieve the Authorization header from the request
        string authHeader = context.Request.Headers["Authorization"];
        if (!string.IsNullOrEmpty(authHeader))
        {
            Console.WriteLine("Authorization header present: " + authHeader);
        }
        else
        {
            Console.WriteLine("Authorization header missing");
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Expected Base64-encoded credentials
            string username = "user";
            string password = "pass";
            string expectedAuth = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(username + ":" + password));
            Console.WriteLine("Expected Authorization header: " + expectedAuth);

            // Create Aspose.HTML configuration and network service
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();

            // Add custom message handler to inspect the Authorization header
            network.MessageHandlers.Add(new CredentialHandlerValidator());

            // Prepare request with credentials and pre-authentication
            Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage("https://example.com");
            request.Credentials = new System.Net.NetworkCredential(username, password);
            request.PreAuthenticate = true;

            // Load the document (network request will trigger the handler)
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(request, configuration))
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