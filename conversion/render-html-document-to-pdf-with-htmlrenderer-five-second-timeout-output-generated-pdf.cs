// Render an HTML document to PDF with HtmlRenderer, applying a five-second timeout, and output the generated PDF file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, PDF!</h1></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath);
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();

            // Render with a 5-second timeout (5000 milliseconds)
            renderer.Render(device, 5000, document);

            Console.WriteLine($"PDF generated at: {outputPath}");

            // Clean up
            renderer.Dispose();
            device.Dispose();
            document.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}