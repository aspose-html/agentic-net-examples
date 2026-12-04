// Adjust ImageSaveOptions.HorizontalResolution to 72 DPI while keeping default vertical resolution, then convert EPUB to JPG.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare input EPUB file path
            string dataDir = "Data";
            System.IO.Directory.CreateDirectory(dataDir);
            string inputPath = System.IO.Path.Combine(dataDir, "sample.epub");

            // Create a minimal EPUB file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Prepare output JPG file path
            string outputDir = "Output";
            System.IO.Directory.CreateDirectory(outputDir);
            string outputPath = System.IO.Path.Combine(outputDir, "output.jpg");

            // Open EPUB file stream
            using (System.IO.FileStream stream = System.IO.File.OpenRead(inputPath))
            {
                // Configure image save options with JPEG format and horizontal resolution 72 DPI
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.HorizontalResolution = 72; // Set horizontal DPI, keep default vertical DPI

                // Convert EPUB to JPG
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            System.Console.WriteLine("EPUB conversion to JPG completed successfully.");
            System.Console.WriteLine("Output file: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}