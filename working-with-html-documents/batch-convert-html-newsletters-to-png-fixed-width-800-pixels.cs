// Batch convert HTML newsletters, converting each to PNG with a fixed width of 800 pixels.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML files
            string[] htmlFiles = new string[]
            {
                "newsletter1.html",
                "newsletter2.html",
                "newsletter3.html"
            };

            // Create minimal sample files if they do not exist
            foreach (var path in htmlFiles)
            {
                if (!File.Exists(path))
                {
                    File.WriteAllText(path, "<html><body><h1>Sample Newsletter</h1><p>Placeholder content.</p></body></html>");
                }
            }

            // Output directory
            string outputDir = "output_images";
            Directory.CreateDirectory(outputDir);

            foreach (var htmlPath in htmlFiles)
            {
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(htmlPath);
                string outputPath = Path.Combine(outputDir, fileNameWithoutExt + ".png");

                // Configure image save options with fixed width 800 pixels
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                options.PageSetup.AnyPage.Size = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromPixels(800),
                    Aspose.Html.Drawing.Length.FromPixels(0));
                options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToWidestContentWidth;

                // Load HTML document
                var document = new Aspose.Html.HTMLDocument(htmlPath);

                // Convert to PNG
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }

            Console.WriteLine("Batch conversion completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}