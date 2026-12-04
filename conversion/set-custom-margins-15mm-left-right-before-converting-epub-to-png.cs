// Use ImageSaveOptions to set custom margins of 15mm on left and right before converting EPUB to PNG.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path (replace with actual path if needed)
            string inputPath = "sample.epub";
            // Output PNG file path
            string outputPath = "output.png";

            // Ensure the input file exists; create a minimal placeholder if not
            if (!File.Exists(inputPath))
            {
                // Create an empty EPUB file as a placeholder (real EPUB content required for meaningful conversion)
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Open the EPUB file stream
            using (FileStream stream = File.OpenRead(inputPath))
            {
                // Create image save options
                ImageSaveOptions options = new ImageSaveOptions();

                // Define left and right margins of 15 mm
                Length leftMargin = Unit.FromMillimeters(15);
                Length rightMargin = Unit.FromMillimeters(15);
                Length topMargin = Unit.FromMillimeters(0);
                Length bottomMargin = Unit.FromMillimeters(0);
                Margin margin = new Margin(leftMargin, topMargin, rightMargin, bottomMargin);

                // Define a page size (example: 800x600 pixels)
                Size pageSize = new Size(800, 600);
                Page page = new Page(pageSize, margin);

                // Apply the page setup with the custom margins
                options.PageSetup.AnyPage = page;

                // Convert EPUB to PNG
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