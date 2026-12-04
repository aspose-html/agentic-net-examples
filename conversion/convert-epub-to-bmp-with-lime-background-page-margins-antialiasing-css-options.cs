// Convert an EPUB to BMP images with background color lime, page margins, antialiasing enabled, and CSS options.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string epubPath = "sample.epub";
            string outputDir = "output_images";

            // Ensure the output directory exists
            Directory.CreateDirectory(outputDir);

            using (Stream stream = File.OpenRead(epubPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                options.UseAntialiasing = true;
                options.BackgroundColor = System.Drawing.Color.Lime;

                // Set page size and margins
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(800, 600),
                    new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Unit.FromInches(0.5))
                );

                // Set CSS rendering options
                options.Css.MediaType = Aspose.Html.Rendering.MediaType.Screen;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputDir);
            }

            Console.WriteLine("EPUB conversion to BMP images completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}