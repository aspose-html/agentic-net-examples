// Convert an EPUB to JPG while setting ImageSaveOptions.UseAntialiasing to false and resolution to 100 DPI, then save image.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string dataDir = "Data";
            string inputPath = System.IO.Path.Combine(dataDir, "sample.epub");
            string outputDir = "Output";
            string outputPath = System.IO.Path.Combine(outputDir, "output.jpg");

            // Ensure directories exist
            System.IO.Directory.CreateDirectory(dataDir);
            System.IO.Directory.CreateDirectory(outputDir);

            // Create a placeholder EPUB file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                using (System.IO.FileStream placeholder = System.IO.File.Create(inputPath))
                {
                    // Write minimal content (empty file for demonstration)
                }
            }

            // Open the EPUB file stream
            using (System.IO.FileStream stream = System.IO.File.OpenRead(inputPath))
            {
                // Configure image save options
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.UseAntialiasing = false;
                options.HorizontalResolution = 100;
                options.VerticalResolution = 100;

                // Convert EPUB to JPEG
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB has been successfully converted to JPEG.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}