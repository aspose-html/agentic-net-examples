// Convert an MHTML archive to a PNG image while preserving default rendering settings and write to output folder.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Define input MHTML file and output PNG file paths
            string inputPath = "sample.mht";
            string outputPath = "output.png";

            // Open the MHTML file as a stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure image save options for PNG format
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);

                // Convert MHTML to PNG
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}