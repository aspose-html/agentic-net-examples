// Implement retry logic in CredentialHandler to resend requests after receiving authentication challenge responses.

using System;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;

class CredentialHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        // First attempt
        Next(context);

        // If authentication failed, try to retry once
        if (context.Response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            string wwwAuth = context.Response.Headers["WWW-Authenticate"];
            if (!string.IsNullOrEmpty(wwwAuth))
            {
                string nonce = string.Empty;
                foreach (string part in wwwAuth.Split(','))
                {
                    string trimmed = part.Trim();
                    if (trimmed.StartsWith("nonce=", StringComparison.OrdinalIgnoreCase))
                    {
                        // Extract value without surrounding quotes
                        int start = trimmed.IndexOf('=') + 1;
                        if (start < trimmed.Length)
                        {
                            string value = trimmed.Substring(start).Trim('\"');
                            nonce = value;
                        }
                        break;
                    }
                }
                Console.WriteLine("Server nonce: " + nonce);
            }

            // Retry the request once
            Next(context);
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration and network service
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new CredentialHandler());

            // Prepare request with credentials
            Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage("https://example.com");
            request.Credentials = new System.Net.NetworkCredential("username", "password");
            request.PreAuthenticate = true;

            // Load the document using the request and configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(request, configuration))
            {
                Console.WriteLine("Document loaded successfully. Title: " + document.Title);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}