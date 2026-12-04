// Use a using block to ensure RequestMessage and ResponseMessage are disposed after the operation.

using System;
using System.Collections.Generic;
using System.Net;

namespace AsposeHtmlExample
{
    public sealed class LogMessageHandler : Aspose.Html.Net.MessageHandler
    {
        private readonly List<string> _messages = new List<string>();
        public IReadOnlyList<string> Messages => _messages.AsReadOnly();

        public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
        {
            // Continue the pipeline
            Next(context);

            // Ensure RequestMessage and ResponseMessage are disposed
            using (context.Request)
            using (context.Response)
            {
                _messages.Add($"Request {context.Request.RequestUri} returned status {context.Response.StatusCode}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Create configuration and obtain network service
                var configuration = new Aspose.Html.Configuration();
                var networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();

                // Add custom message handler
                var handler = new LogMessageHandler();
                networkService.MessageHandlers.Add(handler);

                // Load a sample HTML document
                using (var document = new Aspose.Html.HTMLDocument("https://example.com", configuration))
                {
                    // Document is loaded; no further action needed for this example
                }

                // Output logged request/response information
                foreach (var message in handler.Messages)
                {
                    Console.WriteLine(message);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}