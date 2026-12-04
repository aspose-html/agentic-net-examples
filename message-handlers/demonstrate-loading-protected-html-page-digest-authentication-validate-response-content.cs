// Demonstrate loading a protected HTML page using Digest authentication and validate the response content.

using System;
using System.Net;

class DigestHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Next(context);
        if (context.Response.StatusCode != System.Net.HttpStatusCode.Unauthorized)
            return;

        string wwwAuth = context.Response.Headers["WWW-Authenticate"];
        if (string.IsNullOrEmpty(wwwAuth))
            return;

        string nonce = string.Empty;
        foreach (string part in wwwAuth.Split(','))
        {
            string trimmed = part.Trim();
            if (trimmed.StartsWith("nonce=", StringComparison.OrdinalIgnoreCase))
            {
                // Remove the leading 'nonce=' and surrounding quotes
                nonce = trimmed.Substring(7, trimmed.Length - 8);
                break;
            }
        }

        Console.WriteLine("Server nonce: " + nonce);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration and network service
            using var configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new DigestHandler());

            // Prepare request with Digest authentication
            var request = new Aspose.Html.Net.RequestMessage("https://example.com/protected");
            request.Credentials = new NetworkCredential("username", "password");
            request.PreAuthenticate = true;

            // Load the protected HTML page
            using var document = new Aspose.Html.HTMLDocument(request, configuration);

            // Validate response content
            var bodyElement = document.Body as Aspose.Html.HTMLElement;
            if (bodyElement != null)
            {
                string content = bodyElement.InnerHTML;
                if (!string.IsNullOrEmpty(content))
                {
                    Console.WriteLine("Page loaded successfully. Content length: " + content.Length);
                }
                else
                {
                    Console.WriteLine("Page loaded but body is empty.");
                }
            }
            else
            {
                Console.WriteLine("Failed to retrieve the body element.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}