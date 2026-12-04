// Convert EPUB to XPS with HorizontalResolution 350 dpi and VerticalResolution 250 dpi, saving to XpsResMix.xps.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path (replace with an actual EPUB file if needed)
            string inputPath = "sample.epub";
            // Ensure the input file exists (create a placeholder if it does not)
            if (!File.Exists(inputPath))
            {
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Output XPS file path
            string outputPath = "XpsResMix.xps";

            // Open the EPUB file as a read stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure XPS save options with desired resolution
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                // Set resolution if supported
                options.HorizontalResolution = 350;
                options.VerticalResolution = 250;

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to XPS with mixed resolution.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}