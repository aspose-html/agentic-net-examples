// Set ImageSaveOptions.PageSetup to custom margins of 10mm on all sides before converting EPUB to JPG, producing the image.

using System;
using System.IO;
using System.Drawing;

namespace AsposeHtmlEpubToJpg
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Input EPUB file path (replace with an existing file path if needed)
                string inputPath = "sample.epub";
                // Output JPEG file path
                string outputPath = "output.jpg";

                // Ensure the input file exists; create a minimal placeholder if not
                if (!File.Exists(inputPath))
                {
                    // Create an empty EPUB file as a placeholder (real EPUB content required for meaningful conversion)
                    File.WriteAllBytes(inputPath, new byte[0]);
                }

                using (Stream stream = File.OpenRead(inputPath))
                {
                    // Configure image save options for JPEG
                    var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                    options.UseAntialiasing = true;
                    options.HorizontalResolution = 300;
                    options.VerticalResolution = 300;
                    options.BackgroundColor = Color.White;

                    // Set custom margins of 10 mm on all sides
                    var marginLength = Aspose.Html.Drawing.Unit.FromMillimeters(10);
                    var page = new Aspose.Html.Drawing.Page(
                        new Aspose.Html.Drawing.Size(800, 600),
                        new Aspose.Html.Drawing.Margin(marginLength, marginLength, marginLength, marginLength)
                    );
                    options.PageSetup.AnyPage = page;

                    // Convert EPUB to JPEG
                    Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                }

                Console.WriteLine("EPUB has been successfully converted to JPEG.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}