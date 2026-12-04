// Enable compression of the HTML output to reduce file size for faster transmission.

using System;
using System.IO;
using System.IO.Compression;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
            string baseUri = "about:blank";

            // Load HTML from string
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri))
            {
                // Save HTML to a file
                string htmlPath = Path.Combine(Path.GetTempPath(), "sample.html");
                document.Save(htmlPath);

                // Compress the saved HTML file using GZip
                string gzPath = Path.Combine(Path.GetTempPath(), "sample.html.gz");
                using (FileStream originalFile = File.OpenRead(htmlPath))
                using (FileStream compressedFile = File.Create(gzPath))
                using (GZipStream compressionStream = new GZipStream(compressedFile, CompressionLevel.Optimal))
                {
                    originalFile.CopyTo(compressionStream);
                }

                Console.WriteLine($"HTML saved to: {htmlPath}");
                Console.WriteLine($"Compressed HTML saved to: {gzPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}