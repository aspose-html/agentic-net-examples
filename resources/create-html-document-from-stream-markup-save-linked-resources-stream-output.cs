// Create HTMLDocument from a Stream containing markup and save with linked resources folder as stream_output.html.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Saving;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare output directory
            string outputDir = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "output");
            System.IO.Directory.CreateDirectory(outputDir);
            string outputPath = System.IO.Path.Combine(outputDir, "stream_output.html");

            // Sample HTML markup
            string htmlContent = "<html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1><img src=\"https://example.com/image.png\" alt=\"Sample Image\" /></body></html>";

            // Create a memory stream from the markup
            using (MemoryStream htmlStream = new MemoryStream(Encoding.UTF8.GetBytes(htmlContent)))
            {
                // Load HTMLDocument from stream
                using (HTMLDocument document = new HTMLDocument(htmlStream, "about:blank"))
                {
                    // Save HTML with linked resources folder
                    HTMLSaveOptions saveOptions = new HTMLSaveOptions();
                    document.Save(outputPath, saveOptions);
                }
            }

            Console.WriteLine("HTML document saved successfully to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}