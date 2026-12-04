// Convert EPUB to BMP while adding title metadata through ImageSaveOptions to preserve document information.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "output.bmp";

            // Create a minimal placeholder EPUB file if it does not exist
            if (!File.Exists(inputPath))
            {
                // EPUB files are ZIP archives; write a simple ZIP header as placeholder
                File.WriteAllBytes(inputPath, new byte[] { 0x50, 0x4B, 0x03, 0x04 });
            }

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                // Configure image save options for BMP format
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(
                    Aspose.Html.Rendering.Image.ImageFormat.Bmp);

                // Set supported properties
                options.UseAntialiasing = true;
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;
                options.BackgroundColor = System.Drawing.Color.AliceBlue;

                // Note: ImageSaveOptions does not expose a Title property; metadata cannot be set here.

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB conversion to BMP completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}