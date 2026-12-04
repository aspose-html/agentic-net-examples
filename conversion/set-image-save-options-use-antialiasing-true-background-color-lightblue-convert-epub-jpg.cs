// Set ImageSaveOptions.UseAntialiasing to true and ImageSaveOptions.BackgroundColor to lightblue, then convert EPUB to JPG.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file and output JPEG file paths
            string inputPath = "sample.epub";
            string outputPath = "output.jpg";

            // Create minimal sample EPUB file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                // For demonstration, create an empty file (real EPUB content required for actual conversion)
                System.IO.File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Configure image save options for JPEG with antialiasing and light blue background
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.UseAntialiasing = true;
            options.BackgroundColor = System.Drawing.Color.LightBlue;

            // Open the EPUB file stream
            using (var stream = new System.IO.FileStream(inputPath, System.IO.FileMode.Open, System.IO.FileAccess.Read))
            {
                // Convert EPUB to JPEG
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine($"EPUB has been successfully converted to JPEG: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}