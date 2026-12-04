// Convert an EPUB to BMP images with custom page dimensions 1024 by 768 points.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file (ensure this file exists in the working directory)
            string inputPath = "sample.epub";

            // Output folder for BMP images
            string outputPath = "output_images";
            Directory.CreateDirectory(outputPath);

            // Open the EPUB file as a stream
            Stream stream = File.OpenRead(inputPath);

            // Configure image save options for BMP format
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);
            options.UseAntialiasing = true;
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            options.BackgroundColor = System.Drawing.Color.White;

            // Set custom page dimensions (1024 x 768 points)
            Page page = new Page(new Size(1024, 768), new Margin(0, 0, 0, 0));
            options.PageSetup.AnyPage = page;

            // Convert EPUB to BMP images
            Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}