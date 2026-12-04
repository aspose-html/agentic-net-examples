// Configure ImageSaveOptions to enable progressive rendering for JPEG output when converting large MHTML files.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input MHTML file path (replace with your actual file if needed)
            string inputPath = "sample.mhtml";
            // Output JPEG file path
            string outputPath = "output.jpg";

            // Ensure the input file exists; create a minimal sample if it does not
            if (!File.Exists(inputPath))
            {
                // Create a simple MHTML file with minimal content
                File.WriteAllText(inputPath, "<html><body><p>Sample MHTML content.</p></body></html>");
            }

            // Open the source MHTML as a stream
            System.IO.Stream stream = System.IO.File.OpenRead(inputPath);

            // Configure image save options for JPEG output
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            // Optional rendering settings
            options.UseAntialiasing = true;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Note: Aspose.HTML does not expose a property to enable progressive JPEG rendering.
            // The conversion will use the default JPEG settings provided by the library.

            // Convert MHTML to JPEG image
            Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);

            // Clean up the stream
            stream.Dispose();

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}