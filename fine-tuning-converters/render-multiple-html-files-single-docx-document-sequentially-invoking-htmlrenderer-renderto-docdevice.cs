// Render multiple HTML files into a single DOCX document by sequentially invoking HtmlRenderer.RenderTo on a DocDevice.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Rendering.Doc;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // Define output DOCX path
            string outputDocx = Path.Combine(outputDir, "CombinedDocument.docx");

            // Prepare sample HTML input files
            string[] inputFiles = new string[]
            {
                Path.Combine(outputDir, "sample1.html"),
                Path.Combine(outputDir, "sample2.html")
            };

            // Create minimal HTML content for each file
            string[] htmlContents = new string[]
            {
                "<!DOCTYPE html><html><body><h1>First Document</h1><p>This is the first HTML file.</p></body></html>",
                "<!DOCTYPE html><html><body><h1>Second Document</h1><p>This is the second HTML file.</p></body></html>"
            };

            for (int i = 0; i < inputFiles.Length; i++)
            {
                File.WriteAllText(inputFiles[i], htmlContents[i]);
            }

            // Set up DOCX rendering options and device
            DocRenderingOptions docOptions = new DocRenderingOptions();
            DocDevice device = new DocDevice(docOptions, outputDocx);

            // Render each HTML file sequentially into the same DOCX document
            foreach (string htmlPath in inputFiles)
            {
                HTMLDocument document = new HTMLDocument(htmlPath);
                document.RenderTo(device);
                document.Dispose();
            }

            // Clean up device
            device.Dispose();

            Console.WriteLine("Successfully created DOCX file at: " + outputDocx);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}