// Render an EPUB document to BMP using ImageDevice and save the generated BMP image to disk.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path (replace with an actual file path as needed)
            string epubPath = "sample.epub";
            // Output BMP image path
            string outputPath = "output.bmp";

            // Ensure the input file exists; for demonstration purposes we assume it does.
            if (!File.Exists(epubPath))
            {
                Console.WriteLine($"Input file not found: {epubPath}");
                return;
            }

            using (Stream epubStream = File.OpenRead(epubPath))
            {
                // Configure image save options for BMP format
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                // Convert the EPUB to a BMP image and save to the specified path
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine("EPUB has been successfully rendered to BMP.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}