// Convert an EPUB to GIF images with custom page margins of twenty units and default background.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path (replace with an actual file if needed)
            string inputPath = "sample.epub";

            // Ensure the input file exists (create an empty placeholder if not)
            if (!File.Exists(inputPath))
            {
                // Creating a minimal placeholder EPUB file (empty content)
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            using (FileStream stream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                // Configure image save options for GIF format
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                options.UseAntialiasing = true;

                // Define page size and uniform margin of 20 units
                var page = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(800, 600),
                    new Aspose.Html.Drawing.Margin(20));

                options.PageSetup.AnyPage = page;

                // Output directory and file pattern
                string outputDir = "output";
                Directory.CreateDirectory(outputDir);
                string outputPath = Path.Combine(outputDir, "page.gif");

                // Convert EPUB to GIF images
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB conversion to GIF completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}