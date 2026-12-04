// Convert an EPUB to GIF images with background color transparent and save to subfolder.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path (replace with an actual file path as needed)
            string inputPath = "sample.epub";

            // Ensure the output subfolder exists
            string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "output_gif");
            Directory.CreateDirectory(outputDirectory);

            // Output path (base name; the converter will generate separate GIF files per page)
            string outputPath = Path.Combine(outputDirectory, "page.gif");

            using (FileStream stream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                options.BackgroundColor = Color.Transparent;
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB conversion to GIF images completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}