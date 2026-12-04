// Convert MHTML to TIFF image while configuring ImageSaveOptions.Compression to LZW for lossless storage.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.tiff";

            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "MHTML content placeholder");
            }

            Stream stream = File.OpenRead(inputPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            // Set compression to LZW for lossless storage (if supported)
            options.Compression = Aspose.Html.Rendering.Image.Compression.LZW;

            Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            stream.Dispose();

            Console.WriteLine("MHTML has been successfully converted to TIFF at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}