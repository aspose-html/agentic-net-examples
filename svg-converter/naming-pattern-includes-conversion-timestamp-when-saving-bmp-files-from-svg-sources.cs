// Create a naming pattern that includes conversion timestamp when saving BMP files from SVG sources.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define source SVG path
            string sourcePath = "sample.svg";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><circle cx='100' cy='100' r='80' fill='green' /></svg>";
                System.IO.File.WriteAllText(sourcePath, svgContent);
            }

            // Prepare image save options for BMP format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);

            // Build output file name with timestamp
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string outputPath = $"converted_{timestamp}.bmp";

            // Perform SVG to BMP conversion
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine($"Conversion completed. BMP saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}