// Use ImageSaveOptions to set custom page dimensions of 640x480 before converting EPUB to JPG, producing standard video size.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file (ensure this file exists)
            string inputPath = "sample.epub";
            // Output JPEG file
            string outputPath = "output.jpg";

            // Open the EPUB file as a stream
            using (FileStream stream = File.OpenRead(inputPath))
            {
                // Configure image save options for JPEG with custom page size 640x480
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.UseAntialiasing = true;

                // Set custom page dimensions (640x480) with zero margins
                Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(640, 480),
                    new Aspose.Html.Drawing.Margin(0));
                options.PageSetup.AnyPage = page;

                // Convert EPUB to JPEG
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}