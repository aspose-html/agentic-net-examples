// Add start and stop logging handlers around each network request to produce detailed performance reports per document.

using System;
using System.IO;
using System.Diagnostics;

namespace AsposeHtmlExample
{
    public sealed class TimeLoggerMessageHandler : Aspose.Html.Net.MessageHandler
    {
        public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
        {
            DateTime startTime = DateTime.UtcNow;
            Next(context);
            DateTime endTime = DateTime.UtcNow;
            TimeSpan elapsed = endTime - startTime;

            Debug.WriteLine("Request: " + context.Request.RequestUri);
            Debug.WriteLine("Start: " + startTime.ToString("O"));
            Debug.WriteLine("End: " + endTime.ToString("O"));
            Debug.WriteLine("Elapsed: " + elapsed.TotalMilliseconds + " ms");
        }
    }

    class Program
    {
        static void Main()
        {
            try
            {
                // Create configuration and obtain the network service
                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();

                // Insert the custom message handler at the beginning of the pipeline
                networkService.MessageHandlers.Insert(0, new TimeLoggerMessageHandler());

                // Sample HTML content
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";

                // Load the document from the inline HTML string (use two‑argument constructor)
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
                {
                    // Save the document to a file
                    string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
                    document.Save(outputPath);
                    Console.WriteLine("Document saved to: " + outputPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}