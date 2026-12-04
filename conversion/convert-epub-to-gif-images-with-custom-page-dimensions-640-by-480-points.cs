// Convert an EPUB to GIF images with custom page dimensions 640 by 480 points.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            if (!File.Exists(inputPath))
            {
                // Create a placeholder EPUB file (empty content for demonstration)
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            using (FileStream stream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                options.UseAntialiasing = true;
                options.HorizontalResolution = 96;
                options.VerticalResolution = 96;

                var page = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(640, 480),
                    new Aspose.Html.Drawing.Margin(0, 0, 0, 0));

                options.PageSetup.AnyPage = page;

                string outputPath = "output.gif";

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);

                Console.WriteLine("EPUB conversion to GIF completed. Output file: " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}