// Implement an authentication handler that validates required headers and returns error response when missing.

namespace Example
{
    class AuthHandler : Aspose.Html.Net.MessageHandler
    {
        public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
        {
            const string headerName = "X-My-Header";
            if (string.IsNullOrEmpty(context.Request.Headers[headerName]))
            {
                context.Response.StatusCode = System.Net.HttpStatusCode.Unauthorized;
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
                // Create configuration
                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

                // Get network service and add authentication handler
                Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
                network.MessageHandlers.Add(new AuthHandler());

                // Create request with required header
                Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage("https://example.com");
                request.Headers["X-My-Header"] = "SecretToken";

                // Load document using the request and configuration
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(request, configuration))
                {
                    string outputPath = "output.html";
                    document.Save(outputPath);
                    System.Console.WriteLine("Document saved to " + outputPath);
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}