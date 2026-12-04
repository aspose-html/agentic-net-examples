// Convert a batch of HTML files to TIFF images while applying different compression levels per file.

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
            // Input and output directories
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "HTMLInputs");
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "TiffOutputs");
            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            // Example: create sample HTML files if none exist
            if (Directory.GetFiles(inputFolder, "*.html").Length == 0)
            {
                File.WriteAllText(Path.Combine(inputFolder, "sample1.html"), "<html><body><h1>Sample 1</h1></body></html>");
                File.WriteAllText(Path.Combine(inputFolder, "sample2.html"), "<html><body><h1>Sample 2</h1></body></html>");
            }

            // Process each HTML file
            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                using (HTMLDocument document = new HTMLDocument(htmlPath))
                {
                    ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);

                    // Apply different compression based on file name (example logic)
                    string fileName = Path.GetFileNameWithoutExtension(htmlPath).ToLowerInvariant();
                    if (fileName.Contains("none"))
                    {
                        // Set compression to None when explicitly requested
                        options.Compression = Compression.None;
                    }
                    // For other files, leave the default compression (different from None)

                    // Optional: set resolution (demonstrates further per‑file customization)
                    options.HorizontalResolution = 150;
                    options.VerticalResolution = 150;

                    string outputPath = Path.Combine(outputFolder, fileName + ".tiff");
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}