// Convert an EPUB to JPG with ImageSaveOptions.BackgroundColor set to white, ensuring opaque output.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input and output directories
            string dataDir = "Data";
            string outputDir = "Output";
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            // Path to the EPUB file (sample placeholder)
            string epubPath = Path.Combine(dataDir, "sample.epub");

            // Create a minimal placeholder EPUB file if it does not exist
            if (!File.Exists(epubPath))
            {
                File.WriteAllBytes(epubPath, new byte[0]);
            }

            // Open the EPUB file stream
            using (FileStream stream = File.OpenRead(epubPath))
            {
                // Configure image save options for JPEG with white background (opaque)
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.BackgroundColor = Color.White;

                // Output JPEG path
                string outputPath = Path.Combine(outputDir, "output.jpg");

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);

                Console.WriteLine("EPUB successfully converted to JPEG:");
                Console.WriteLine(outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}