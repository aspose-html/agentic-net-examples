// Return 403 Forbidden from authentication handler when API key validation fails.

using System;
using Aspose.Html;
using Aspose.Html.Net;

class ApiKeyAuthHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        string apiKey = context.Request.Headers["X-API-Key"];
        if (string.IsNullOrEmpty(apiKey))
        {
            context.Response.StatusCode = System.Net.HttpStatusCode.Forbidden;
            return;
        }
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
            var networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(new ApiKeyAuthHandler());

            // Load a protected URL (API key header is missing, handler will set 403)
            using (var document = new Aspose.Html.HTMLDocument("https://example.com/protected", configuration))
            {
                // Attempt to save the document (will trigger the request)
                document.Save("output.html");
                Console.WriteLine("Document processed successfully.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}