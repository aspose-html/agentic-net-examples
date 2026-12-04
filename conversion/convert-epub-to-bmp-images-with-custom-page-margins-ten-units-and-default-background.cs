// Convert an EPUB to BMP images with custom page margins of ten units and default background.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path
            string inputPath = "sample.epub";
            // Output directory for BMP images
            string outputPath = "output";

            // Ensure the output directory exists
            System.IO.Directory.CreateDirectory(outputPath);

            // Open the EPUB file as a stream
            System.IO.Stream stream = System.IO.File.OpenRead(inputPath);

            // Configure image save options for BMP format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);

            // Define page size and margins (10 units on each side)
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(800, 600),
                new Aspose.Html.Drawing.Margin(10, 10, 10, 10));

            // Apply the page setup to the options
            options.PageSetup.AnyPage = page;

            // Perform the conversion
            Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}