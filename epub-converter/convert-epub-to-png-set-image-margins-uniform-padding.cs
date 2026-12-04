// Convert EPUB to PNG and define ImageSaveOptions.Margins to create uniform padding for images.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB and output PNG paths
            string dataDir = "Data";
            string inputFile = Path.Combine(dataDir, "sample.epub");
            string outputDir = "Output";
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "output.png");

            // Open EPUB file stream
            using (FileStream stream = File.OpenRead(inputFile))
            {
                // Configure image save options with PNG format and margins
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                options.UseAntialiasing = true;
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                // Define a page with uniform padding (margin) of 0.5 inches
                var page = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(800, 600),
                    new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Unit.FromInches(0.5))
                );
                options.PageSetup.AnyPage = page;

                // Convert EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB conversion to PNG completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}