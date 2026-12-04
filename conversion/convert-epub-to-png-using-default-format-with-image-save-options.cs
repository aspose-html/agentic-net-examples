// Convert an EPUB file to PNG images using the documented default format using Converter.ConvertEPUB with ImageSaveOptions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input and output directories
            string dataDir = "Data";
            string outputDir = "Output";
            System.IO.Directory.CreateDirectory(dataDir);
            System.IO.Directory.CreateDirectory(outputDir);

            // Path to the EPUB file (create a minimal placeholder if it does not exist)
            string epubPath = System.IO.Path.Combine(dataDir, "sample.epub");
            if (!System.IO.File.Exists(epubPath))
            {
                System.IO.File.WriteAllBytes(epubPath, new byte[0]);
            }

            // Open the EPUB file stream
            using (System.IO.FileStream stream = System.IO.File.OpenRead(epubPath))
            {
                // Use default image save options (PNG format)
                var options = new Aspose.Html.Saving.ImageSaveOptions();

                // Output path for the generated PNG image(s)
                string outputPath = System.IO.Path.Combine(outputDir, "page.png");

                // Convert EPUB to PNG images
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}