// Convert supplied EPUB to JPEG with VerticalResolution set to 600 DPI before calling Converter.ConvertEPUB.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input EPUB and output JPEG paths
            string dataDir = "Data";
            string inputFile = System.IO.Path.Combine(dataDir, "sample.epub");
            string outputDir = "Output";
            System.IO.Directory.CreateDirectory(outputDir);
            string outputPath = System.IO.Path.Combine(outputDir, "output.jpg");

            // Open the EPUB file stream
            using (System.IO.FileStream stream = System.IO.File.OpenRead(inputFile))
            {
                // Configure image save options with JPEG format and 600 DPI vertical resolution
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.VerticalResolution = 600;
                options.HorizontalResolution = 600; // optional, keep aspect ratio

                // Convert EPUB to JPEG
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}