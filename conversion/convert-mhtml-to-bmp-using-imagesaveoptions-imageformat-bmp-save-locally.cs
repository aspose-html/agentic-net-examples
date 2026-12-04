// Convert MHTML to BMP format by creating ImageSaveOptions with ImageFormat.Bmp and saving the result locally.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.bmp";

            Stream stream = File.OpenRead(inputPath);
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);
            // Optional rendering properties
            // options.UseAntialiasing = true;
            // options.HorizontalResolution = 300;
            // options.VerticalResolution = 300;

            Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            Console.WriteLine("MHTML has been successfully converted to BMP.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}