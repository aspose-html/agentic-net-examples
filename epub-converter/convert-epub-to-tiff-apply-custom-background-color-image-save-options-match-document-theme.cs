// Convert EPUB to TIFF while applying a custom background color via ImageSaveOptions to match document theme.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file and output TIFF file paths
            string inputPath = "sample.epub";
            string outputPath = "output.tiff";

            // Create a placeholder EPUB file if it does not exist
            if (!File.Exists(inputPath))
            {
                using (File.Create(inputPath)) { }
            }

            // Open the EPUB file stream
            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options for TIFF with custom background color
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff)
                {
                    Compression = Aspose.Html.Rendering.Image.Compression.None,
                    UseAntialiasing = true,
                    HorizontalResolution = 300,
                    VerticalResolution = 300,
                    BackgroundColor = System.Drawing.Color.AliceBlue
                };

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to TIFF at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}