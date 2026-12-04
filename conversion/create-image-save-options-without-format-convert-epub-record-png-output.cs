// Create ImageSaveOptions without specifying Format, convert EPUB using Converter.ConvertEPUB, and record PNG output file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file path and output PNG file path
            string inputPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "sample.epub");
            string outputPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "output.png");

            // Ensure a sample EPUB file exists (empty placeholder)
            if (!System.IO.File.Exists(inputPath))
            {
                using (var fs = System.IO.File.Create(inputPath))
                {
                    // No content needed for placeholder
                }
            }

            // Open the EPUB file stream
            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                // Create ImageSaveOptions without specifying a format
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();

                // Convert EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB conversion completed. PNG saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}