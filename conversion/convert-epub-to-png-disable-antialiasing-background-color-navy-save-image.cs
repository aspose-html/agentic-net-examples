// Convert an EPUB to PNG while disabling antialiasing and setting background color to navy, then save image.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = "Data";
            string inputPath = Path.Combine(dataDir, "sample.epub");
            string outputPath = Path.Combine(dataDir, "output.png");

            Directory.CreateDirectory(dataDir);

            if (!File.Exists(inputPath))
            {
                using (FileStream fs = File.Create(inputPath))
                {
                    // Create an empty placeholder EPUB file
                }
            }

            using (Stream stream = File.OpenRead(inputPath))
            {
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);
                options.UseAntialiasing = false;
                options.BackgroundColor = Color.Navy;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}