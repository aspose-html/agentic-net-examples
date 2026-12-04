// Design a short‑circuit handler that returns immediate response when specific query parameter is present.

using System;

namespace ShortCircuitExample
{
    class ShortCircuitHandler : Aspose.Html.Net.MessageHandler
    {
        public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
        {
            string uriText = context.Request.RequestUri.ToString();
            if (uriText.Contains("skip=true"))
            {
                // Short-circuit the request; do not forward to the next handler.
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
                // Create configuration and obtain the network service.
                var configuration = new Aspose.Html.Configuration();
                var network = configuration.GetService<Aspose.Html.Services.INetworkService>();

                // Add the short-circuit handler.
                network.MessageHandlers.Add(new ShortCircuitHandler());

                // Load a document that contains the query parameter – the handler will short‑circuit.
                var docWithSkip = new Aspose.Html.HTMLDocument("https://example.com?skip=true");
                Console.WriteLine("Loaded document with skip parameter (handler short‑circuited).");

                // Load a document without the query parameter – normal processing occurs.
                var docWithoutSkip = new Aspose.Html.HTMLDocument("https://example.com");
                Console.WriteLine("Loaded document without skip parameter (normal processing).");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}