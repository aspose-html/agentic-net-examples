// Convert MHTML to JPEG image with custom background color set to light gray using ImageSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input MHTML file path
            string inputPath = "sample.mhtml";
            // Output JPEG file path
            string outputPath = "output.jpg";

            // Open the MHTML file as a stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Create image save options for JPEG format
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

                // Set page size (e.g., 800x600 pixels)
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page()
                {
                    Size = new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Unit.FromPixels(800),
                        Aspose.Html.Drawing.Unit.FromPixels(600))
                };

                // Set custom background color (light gray)
                options.BackgroundColor = System.Drawing.Color.LightGray;

                // Convert MHTML to JPEG
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}