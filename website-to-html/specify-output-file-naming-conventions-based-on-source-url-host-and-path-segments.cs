// Specify output file naming conventions based on source URL host and path segments.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input URL
            string sourceUrl = "https://example.com/articles/2023/summary.html";

            // Parse URL components
            Aspose.Html.Url url = new Aspose.Html.Url(sourceUrl);
            string host = url.Host;
            string path = url.Pathname; // includes leading '/'

            // Build output file name based on host and path segments
            string sanitizedPath = path.Replace("/", "_");
            if (sanitizedPath.StartsWith("_"))
                sanitizedPath = sanitizedPath.Substring(1);
            string outputFileName = host + "_" + sanitizedPath + ".jpg";

            // Prepare output directory
            string outputDir = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "output");
            System.IO.Directory.CreateDirectory(outputDir);
            string outputPath = System.IO.Path.Combine(outputDir, outputFileName);

            // Load HTML document from URL
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourceUrl))
            {
                // Configure image save options
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                // Convert HTML to JPEG image
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }

            Console.WriteLine("Conversion completed. Output saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}