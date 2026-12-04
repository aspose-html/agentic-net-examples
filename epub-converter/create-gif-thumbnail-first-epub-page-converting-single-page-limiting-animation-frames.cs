// Create a GIF thumbnail of the first EPUB page by converting a single page and limiting animation frames.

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
            // Input EPUB file path (replace with actual file if needed)
            string inputPath = "sample.epub";
            // Output GIF thumbnail path
            string outputPath = "thumbnail.gif";

            // Ensure the input file exists (create an empty placeholder if not)
            if (!File.Exists(inputPath))
            {
                using (FileStream placeholder = File.Create(inputPath))
                {
                    // Placeholder content; real EPUB should be provided for actual conversion
                }
            }

            using (FileStream stream = File.OpenRead(inputPath))
            {
                // Configure image save options for GIF
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
                options.UseAntialiasing = true;
                options.HorizontalResolution = 96;
                options.VerticalResolution = 96;

                // Define a page size for the thumbnail (e.g., 200x200 pixels with 10px margin)
                Page thumbnailPage = new Page(
                    new Size(200, 200),
                    new Margin(10)
                );
                options.PageSetup.AnyPage = thumbnailPage;

                // Convert the first page of the EPUB to a GIF thumbnail
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine($"Thumbnail GIF created at: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}