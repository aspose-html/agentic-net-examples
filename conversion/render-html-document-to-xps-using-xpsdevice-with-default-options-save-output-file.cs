// Render an HTML document to XPS using XpsDevice with default options and save the XPS output file.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define sample HTML content
            string htmlContent = "<html><body><h1>Hello, XPS!</h1></body></html>";

            // Create HTMLDocument from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Define output XPS file path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.xps");

            // Create XPS rendering device
            var device = new Aspose.Html.Rendering.Xps.XpsDevice(outputPath);

            // Render the document to XPS
            document.RenderTo(device);

            Console.WriteLine("XPS file saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}