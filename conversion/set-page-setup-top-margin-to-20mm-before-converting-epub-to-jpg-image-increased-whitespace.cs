// Set ImageSaveOptions.PageSetup top margin to 20mm before converting EPUB to JPG, producing image with increased top whitespace.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "output.jpg";

            // Ensure the input file exists (create a minimal placeholder if needed)
            if (!File.Exists(inputPath))
            {
                // Create an empty EPUB file as a placeholder
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            using (Stream stream = File.OpenRead(inputPath))
            {
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);
                options.UseAntialiasing = true;
                options.BackgroundColor = System.Drawing.Color.White;

                // Define page size and top margin of 20mm
                Page page = new Page(
                    new Size(800, 600),
                    new Margin(
                        Length.FromMillimeters(0),   // left
                        Length.FromMillimeters(20),  // top
                        Length.FromMillimeters(0),   // right
                        Length.FromMillimeters(0)    // bottom
                    )
                );

                options.PageSetup.AnyPage = page;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}