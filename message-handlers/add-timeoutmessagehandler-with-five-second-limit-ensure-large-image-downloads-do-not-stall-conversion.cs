// Add a TimeoutMessageHandler with a five‑second limit to ensure large image downloads do not stall conversion.

using System;
using System.IO;

public sealed class TimeoutMessageHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Timeout = TimeSpan.FromSeconds(5);
        Next(context);
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Prepare sample HTML with an external image
            string htmlPath = "sample.html";
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Test</title></head>
<body>
<h1>Image Test</h1>
<img src=""https://via.placeholder.com/1500"" alt=""Large Image"" />
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Output PDF path
            string outputPdf = "output.pdf";

            // Create configuration and add the timeout handler
            var configuration = new Aspose.Html.Configuration();
            var networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(new TimeoutMessageHandler());

            // Load the HTML document using the custom configuration
            var document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            // Set up PDF save options
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF with the configured network timeout
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPdf);

            Console.WriteLine("Conversion completed successfully. Output: " + Path.GetFullPath(outputPdf));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}