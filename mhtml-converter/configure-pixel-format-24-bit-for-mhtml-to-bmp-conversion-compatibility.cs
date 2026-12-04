// Configure ImageSaveOptions to set pixel format to 24‑bit when converting MHTML to BMP for compatibility.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.bmp";

            // Open the source MHTML file
            Stream stream = File.OpenRead(inputPath);
            try
            {
                // Configure image save options for BMP output
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);
                options.UseAntialiasing = false;
                options.HorizontalResolution = 96;
                options.VerticalResolution = 96;

                // Convert MHTML to BMP
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                Console.WriteLine("Conversion completed: " + outputPath);
            }
            finally
            {
                stream.Dispose();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}