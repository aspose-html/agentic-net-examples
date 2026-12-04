// Convert an EPUB file to JPEG using the static Converter.ConvertEPUB method with default settings.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = "Data";
            string outputDir = "Output";
            System.IO.Directory.CreateDirectory(dataDir);
            System.IO.Directory.CreateDirectory(outputDir);

            string epubPath = System.IO.Path.Combine(dataDir, "sample.epub");
            string outputPath = System.IO.Path.Combine(outputDir, "output.jpg");

            // Ensure the sample EPUB file exists (placeholder empty file for demonstration)
            if (!System.IO.File.Exists(epubPath))
            {
                using (var placeholder = System.IO.File.Create(epubPath)) { }
            }

            using (System.IO.FileStream stream = System.IO.File.OpenRead(epubPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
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