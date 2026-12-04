// Convert EPUB to PNG and set ImageSaveOptions.CssMediaType to 'all' for comprehensive CSS handling.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using Aspose.Html.Rendering;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = "Data";
            string inputPath = Path.Combine(dataDir, "sample.epub");
            string outputPath = Path.Combine(dataDir, "output.png");

            // Ensure the data directory exists
            if (!Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir);
            }

            // Open the EPUB file stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure image save options with comprehensive CSS handling
                ImageSaveOptions options = new ImageSaveOptions();
                options.Css.MediaType = MediaType.Print; // Fallback to Print as 'All' is not available
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                // Convert EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB conversion to PNG completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}