// Create an HTMLDocument instance with a target URL and the custom Configuration containing CredentialHandler.

using System;
using System.Net;
using Aspose.Html.Net;
using Aspose.Html.Services;

public class CredentialMessageHandler : Aspose.Html.Net.MessageHandler
{
    private readonly ICredentials _credentials;

    public CredentialMessageHandler(ICredentials credentials)
    {
        _credentials = credentials;
    }

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Credentials = _credentials;
        Next(context);
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Create custom configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Obtain network service from configuration
            INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();

            // Create credential handler with sample credentials
            CredentialMessageHandler credentialHandler = new CredentialMessageHandler(
                new NetworkCredential("username", "password")
            );

            // Add the credential handler to the network service
            networkService.MessageHandlers.Add(credentialHandler);

            // Load HTML document from a target URL using the custom configuration
            using Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("https://example.com", configuration);

            // Output basic information to verify successful loading
            Console.WriteLine("Document loaded successfully.");
            Console.WriteLine("Title: " + document.Title);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}