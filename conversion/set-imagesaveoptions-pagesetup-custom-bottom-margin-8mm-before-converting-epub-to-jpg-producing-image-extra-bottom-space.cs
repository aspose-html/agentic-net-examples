// Set ImageSaveOptions.PageSetup to custom bottom margin of 8mm before converting EPUB to JPG, producing image with extra bottom space.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file and output JPEG file paths
            string inputPath = "sample.epub";
            string outputPath = "output.jpg";

            // Ensure a minimal sample EPUB exists (placeholder content)
            if (!File.Exists(inputPath))
            {
                // Create an empty file just for demonstration; real EPUB should be provided.
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Open the EPUB file as a stream
            using (FileStream stream = File.OpenRead(inputPath))
            {
                // Configure image save options
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.UseAntialiasing = true;
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;
                options.BackgroundColor = System.Drawing.Color.White;

                // Define page size (e.g., 800x600 pixels) with a custom bottom margin of 8 mm
                var page = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(800, 600),
                    new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Length.FromMillimeters(8)) // uniform margin of 8 mm
                );

                // Apply the page setup to the options
                options.PageSetup.AnyPage = page;

                // Convert EPUB to JPEG
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}