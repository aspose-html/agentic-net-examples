// Create a TIFF file from EPUB using ImageSaveOptions set to ImageFormat.Tiff, resulting in epubGraphic.tiff.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string epubPath = "sample.epub";
            string outputPath = "epubGraphic.tiff";

            // Ensure the EPUB file exists; if not, create an empty placeholder.
            if (!File.Exists(epubPath))
            {
                // Create a minimal placeholder file (empty content).
                using (FileStream placeholder = new FileStream(epubPath, FileMode.Create, FileAccess.Write))
                {
                    // No content needed for placeholder.
                }
            }

            using (FileStream stream = new FileStream(epubPath, FileMode.Open, FileAccess.Read))
            {
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed. TIFF saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}