// Apply a naming pattern that prefixes each saved file with the source domain name.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // Input files (URLs)
            string[] inputs = new string[]
            {
                "https://example.com/page1.html",
                "https://contoso.com/page2.html"
            };

            for (int i = 0; i < inputs.Length; i++)
            {
                string inputPath = inputs[i];

                // Load HTML document with base URI
                using (var document = new Aspose.Html.HTMLDocument(inputPath, Directory.GetCurrentDirectory()))
                {
                    // Configure image options
                    var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                    options.HorizontalResolution = 300;
                    options.VerticalResolution = 300;

                    // Extract domain name for prefix
                    var url = new Aspose.Html.Url(inputPath);
                    string domain = url.Hostname;

                    // Build output file name with domain prefix
                    string baseName = Path.GetFileNameWithoutExtension(new Uri(inputPath).AbsolutePath);
                    string fileName = $"{domain}_{baseName}.jpg";
                    string outputPath = Path.Combine(outputDir, fileName);

                    // Convert HTML to JPEG image
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}