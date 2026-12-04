// Demonstrate loading a protected HTML page using NTLM authentication and validate the response content.

using System;
using System.Net;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;

class NtlmAuthHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        string authHeader = context.Request.Headers["Authorization"];
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("NTLM", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = System.Net.HttpStatusCode.Unauthorized;
            return;
        }
        Next(context);
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Create configuration and network service
            var configuration = new Aspose.Html.Configuration();
            var networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(new NtlmAuthHandler());

            // Prepare request with NTLM credentials
            var request = new Aspose.Html.Net.RequestMessage("http://example.com/protected");
            request.Credentials = new NetworkCredential("username", "password", "DOMAIN");
            request.PreAuthenticate = true;

            // Load the protected HTML page
            using (var document = new Aspose.Html.HTMLDocument(request, configuration))
            {
                // Simple validation: check that the title is not empty
                string title = document.Title;
                if (!string.IsNullOrEmpty(title))
                {
                    Console.WriteLine("Page title: " + title);
                }
                else
                {
                    Console.WriteLine("Title is empty or not found.");
                }

                // Additional validation: output body text length
                string bodyText = document.Body.TextContent;
                Console.WriteLine("Body text length: " + (bodyText?.Length ?? 0));
            }

            configuration.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}