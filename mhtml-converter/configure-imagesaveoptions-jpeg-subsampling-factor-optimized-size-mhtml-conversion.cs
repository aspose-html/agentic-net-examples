// Configure ImageSaveOptions to set JPEG subsampling factor for optimized file size during MHTML conversion.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.jpg";

            // Open the source MHTML file stream
            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                // Create ImageSaveOptions for JPEG format
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

                // Optional rendering properties
                options.HorizontalResolution = 96;
                options.VerticalResolution = 96;
                // Note: JPEG subsampling factor cannot be set because the API does not expose such a property.

                // Convert MHTML to JPEG image
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}