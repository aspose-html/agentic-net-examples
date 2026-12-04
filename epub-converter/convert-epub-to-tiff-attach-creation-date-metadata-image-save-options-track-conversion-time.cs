// Convert EPUB to TIFF and attach creation date metadata using ImageSaveOptions to track conversion time.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file path and output TIFF file path
            string inputPath = "sample.epub";
            string outputPath = "output.tiff";

            // Ensure a sample EPUB file exists (empty placeholder for demonstration)
            if (!File.Exists(inputPath))
            {
                using (FileStream placeholder = File.Create(inputPath))
                {
                    // Write minimal EPUB header bytes if needed (optional)
                }
            }

            // Open the EPUB file stream
            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                // Create ImageSaveOptions for TIFF format
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);

                // Note: Aspose.HTML ImageSaveOptions does not provide a property for embedding custom metadata.
                // Therefore, creation date metadata cannot be attached via this API.

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine("EPUB has been successfully converted to TIFF at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion: " + ex.Message);
        }
    }
}