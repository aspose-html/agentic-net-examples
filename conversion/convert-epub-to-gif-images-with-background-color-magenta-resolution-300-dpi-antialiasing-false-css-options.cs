// Convert an EPUB to GIF images with background color magenta, resolution 300 DPI, antialiasing false, and CSS options.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path (replace with an existing file or create a sample one)
            string inputPath = "sample.epub";

            // Ensure the input file exists (create an empty placeholder if necessary)
            if (!File.Exists(inputPath))
            {
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            using (Stream stream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                options.UseAntialiasing = false;
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;
                options.BackgroundColor = System.Drawing.Color.Magenta;
                options.Css.MediaType = Aspose.Html.Rendering.MediaType.Screen;

                string outputPath = "output.gif";

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                Console.WriteLine("EPUB conversion to GIF completed. Output saved to: " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}