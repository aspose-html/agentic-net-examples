// Add a custom handler that retries failed network requests up to three times before aborting.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html.Net;

class RetryHandler : Aspose.Html.Net.MessageHandler
{
    private readonly int _maxRetries;
    public RetryHandler(int maxRetries)
    {
        _maxRetries = maxRetries;
    }

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        for (int attempt = 0; attempt <= _maxRetries; attempt++)
        {
            Next(context);
            if ((int)context.Response.StatusCode < 500)
                break;
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Sample inline HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";

            // Create configuration and add retry handler
            var configuration = new Aspose.Html.Configuration();
            var network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new RetryHandler(2));

            // Load HTML from string (inline content) with a placeholder base URI
            using (var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank", configuration))
            {
                // Set a simple PDF rendering option (optional)
                var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions
                {
                    // Example: set background color
                    BackgroundColor = System.Drawing.Color.White
                };

                // Convert HTML to PDF and save to file
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");
                Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);

                Console.WriteLine($"PDF successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}