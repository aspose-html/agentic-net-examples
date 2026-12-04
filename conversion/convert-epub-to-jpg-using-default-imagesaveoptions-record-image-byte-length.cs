// Convert an EPUB to JPG using default ImageSaveOptions, then record the image file's byte length.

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
            // Define input and output paths
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            string epubPath = Path.Combine(dataDir, "sample.epub");
            string outputPath = Path.Combine(outputDir, "output.jpg");

            // Ensure the EPUB file exists (placeholder if not)
            if (!File.Exists(epubPath))
            {
                // Create an empty placeholder file (conversion will likely fail, but this keeps the example runnable)
                using (FileStream fs = File.Create(epubPath)) { }
            }

            // Open the EPUB file stream
            using (FileStream epubStream = File.OpenRead(epubPath))
            {
                // Use default ImageSaveOptions
                ImageSaveOptions options = new ImageSaveOptions();

                // Convert EPUB to JPG
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            // Record the byte length of the generated image file
            if (File.Exists(outputPath))
            {
                long byteLength = new FileInfo(outputPath).Length;
                Console.WriteLine("Image file byte length: " + byteLength);
            }
            else
            {
                Console.WriteLine("Conversion did not produce an output file.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}