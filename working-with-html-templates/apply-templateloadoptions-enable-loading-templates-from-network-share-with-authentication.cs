// Apply TemplateLoadOptions to enable loading templates from a network share with authentication.

using System;
using System.Net;
using Aspose.Html.Net;

class NetworkCredentialHandler : Aspose.Html.Net.MessageHandler
{
    private readonly ICredentials _credentials;
    public NetworkCredentialHandler(ICredentials credentials)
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
            // Network credentials for the UNC share
            var credentials = new NetworkCredential("username", "password");
            var credentialHandler = new NetworkCredentialHandler(credentials);

            // Create configuration and attach the credential handler
            var configuration = new Aspose.Html.Configuration();
            var networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(credentialHandler);

            // Template load options (e.g., case‑sensitive names)
            var templateLoadOptions = new Aspose.Html.Loading.TemplateLoadOptions();
            templateLoadOptions.NamesAreCaseSensitive = false;

            // Path to the template on a network share
            string templatePath = @"\\server\share\template.html";

            // Load the template using the configuration (credentials are applied)
            using (var document = new Aspose.Html.HTMLDocument(templatePath, configuration))
            {
                // Output some information to verify loading succeeded
                Console.WriteLine("Document title: " + document.Title);
                Console.WriteLine("HTML length: " + (document.DocumentElement != null ? document.DocumentElement.OuterHTML.Length : 0));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}