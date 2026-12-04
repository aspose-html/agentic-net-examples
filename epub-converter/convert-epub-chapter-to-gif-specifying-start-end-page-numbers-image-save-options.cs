// Convert an EPUB chapter to a GIF by specifying start and end page numbers in ImageSaveOptions.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path (replace with an existing file or create a minimal one)
            string inputPath = "sample.epub";
            // Ensure the input file exists; create a placeholder if necessary
            if (!File.Exists(inputPath))
            {
                // Create an empty EPUB file as a placeholder (real EPUB content required for meaningful conversion)
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Output GIF file path
            string outputPath = "chapter.gif";

            // Open the EPUB file as a stream
            using (FileStream stream = File.OpenRead(inputPath))
            {
                // Configure image save options for GIF format
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
                options.UseAntialiasing = true;
                options.HorizontalResolution = 96;
                options.VerticalResolution = 96;

                // Define page size and margins (example values)
                Page page = new Page(
                    new Size(800, 600),
                    new Margin(10, 10, 10, 10)
                );

                // Set the page to be rendered (single page example)
                // Note: Aspose.HTML does not provide direct start/end page range properties for ImageSaveOptions.
                // The AnyPage property is used here to specify which page layout to apply.
                options.PageSetup.AnyPage = page;

                // Convert the EPUB to GIF
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully. Output saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion: " + ex.Message);
        }
    }
}