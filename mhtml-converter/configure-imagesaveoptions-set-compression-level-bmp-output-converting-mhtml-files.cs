// Configure ImageSaveOptions to set compression level for BMP output when converting MHTML files.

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

            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body>Sample</body></html>");
            }

            // Open the source MHTML file
            Stream stream = File.OpenRead(inputPath);

            // Configure image save options for BMP format
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);
            // Note: Compression level for BMP is not supported by ImageSaveOptions in Aspose.HTML.

            // Convert MHTML to BMP image
            Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);

            stream.Close();

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}