// Apply Css.MediaType set to Print during EPUB to PNG conversion, then save the rendered image.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file and output PNG file paths
            string dataDir = "Data";
            string inputPath = System.IO.Path.Combine(dataDir, "sample.epub");
            string outputPath = System.IO.Path.Combine(dataDir, "output.png");

            // Ensure the data directory exists (create if missing)
            if (!System.IO.Directory.Exists(dataDir))
            {
                System.IO.Directory.CreateDirectory(dataDir);
            }

            // Open the EPUB file stream
            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                // Configure image save options with PNG format
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                // Set CSS media type to Print for rendering
                options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

                // Perform the conversion from EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to PNG: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}