// Render multiple HTML files into a single XPS document by sequentially calling HtmlRenderer.RenderTo on one XpsDevice.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define output XPS file path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "merged_output.xps");

            // Create XPS device
            Aspose.Html.Rendering.Xps.XpsDevice device = new Aspose.Html.Rendering.Xps.XpsDevice(outputPath);

            // Create HTML renderer
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();

            // Sample input HTML file paths
            string[] inputFiles = new string[]
            {
                Path.Combine(Directory.GetCurrentDirectory(), "sample1.html"),
                Path.Combine(Directory.GetCurrentDirectory(), "sample2.html")
            };

            // Ensure sample HTML files exist
            if (!File.Exists(inputFiles[0]))
            {
                File.WriteAllText(inputFiles[0], "<!DOCTYPE html><html><body><h1>First Document</h1><p>This is the first HTML file.</p></body></html>");
            }
            if (!File.Exists(inputFiles[1]))
            {
                File.WriteAllText(inputFiles[1], "<!DOCTYPE html><html><body><h1>Second Document</h1><p>This is the second HTML file.</p></body></html>");
            }

            // Render each HTML document sequentially to the same XPS device
            foreach (string htmlPath in inputFiles)
            {
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);
                renderer.Render(device, document);
                // Optionally dispose the document if needed
                document.Dispose();
            }

            // Dispose the device to finalize the XPS file
            device.Dispose();

            Console.WriteLine("Successfully merged HTML files into XPS: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}