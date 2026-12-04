// Convert EPUB to TIFF using ImageSaveOptions.Margins to ensure consistent spacing around rendered pages.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

public class Program
{
    public static void Main()
    {
        try
        {
            // Input EPUB file path and output TIFF file path
            string inputPath = "sample.epub";
            string outputPath = "output.tiff";

            // Open the EPUB file stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure image save options for TIFF output
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff)
                {
                    Compression = Compression.None,
                    UseAntialiasing = true,
                    HorizontalResolution = 300,
                    VerticalResolution = 300,
                    BackgroundColor = System.Drawing.Color.White
                };

                // Set page size and uniform margins (left, top, right, bottom)
                options.PageSetup.AnyPage = new Page(
                    new Size(800, 1000),
                    new Margin(20, 20, 20, 20)
                );

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to TIFF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Conversion failed: " + ex.Message);
        }
    }
}