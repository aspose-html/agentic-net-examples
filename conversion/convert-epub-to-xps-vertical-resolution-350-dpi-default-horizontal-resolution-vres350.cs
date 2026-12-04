// Convert EPUB to XPS with VerticalResolution set to 350 dpi and HorizontalResolution default, saving to VRes350.xps.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "VRes350.xps";

            // Ensure a sample EPUB file exists (empty placeholder)
            if (!File.Exists(inputPath))
            {
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Open the EPUB file as a stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure XPS save options with vertical resolution set to 350 DPI
                XpsSaveOptions options = new XpsSaveOptions();
                options.VerticalResolution = 350;
                // HorizontalResolution remains default

                // Convert EPUB to XPS
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}