// Use Converter.RenderTo with PdfDevice to generate a PDF that includes JavaScript alerts from the source HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML with a JavaScript alert
            string htmlContent = "<html><head><script>alert('Hello from JavaScript');</script></head><body><h1>Sample</h1></body></html>";
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            File.WriteAllText(inputPath, htmlContent);

            // Output PDF path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");

            // Enable script execution
            var config = new Aspose.Html.Configuration();
            config.Security |= Aspose.Html.Sandbox.Scripts;

            // Load HTML document with configuration
            var document = new Aspose.Html.HTMLDocument(inputPath, config);

            // Render to PDF using HtmlRenderer and PdfDevice
            var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath);
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(pdfDevice, document);
            pdfDevice.Dispose();

            Console.WriteLine("PDF generated successfully at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}