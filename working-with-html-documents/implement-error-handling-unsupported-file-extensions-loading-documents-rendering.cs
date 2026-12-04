// Implement error handling for unsupported file extensions when loading documents for rendering.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Rendering.Pdf;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            // Ensure sample input exists
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><body><h1>Hello Aspose HTML</h1></body></html>");
            }

            // Validate file extension
            string ext = Path.GetExtension(inputPath).ToLowerInvariant();
            if (ext != ".html" && ext != ".htm")
            {
                throw new NotSupportedException($"Unsupported file extension '{ext}'. Only .html and .htm are supported.");
            }

            // Load and render
            using (HTMLDocument document = new HTMLDocument(inputPath))
            using (PdfDevice device = new PdfDevice(outputPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine("Rendering completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}