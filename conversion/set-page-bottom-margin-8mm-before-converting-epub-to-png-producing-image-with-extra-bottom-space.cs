// Set ImageSaveOptions.PageSetup to custom bottom margin of 8mm before converting EPUB to PNG, producing image with extra bottom space.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "output.png";

            using (Stream stream = File.OpenRead(inputPath))
            {
                var options = new ImageSaveOptions();
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                var page = new Page(
                    new Size(
                        Length.FromPixels(800),
                        Length.FromPixels(600)),
                    new Margin(
                        Length.FromPixels(0),   // left
                        Length.FromPixels(0),   // top
                        Length.FromPixels(0),   // right
                        Length.FromMillimeters(8) // bottom
                    )
                );

                options.PageSetup.AnyPage = page;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to PNG with custom bottom margin.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}