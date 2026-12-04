// Load an SVG from a memory stream and convert it directly to BMP using ImageSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample SVG content
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><circle cx='100' cy='100' r='80' fill='green' /></svg>";

            // Load SVG into a memory stream
            using (MemoryStream svgStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(svgContent)))
            {
                // Read the stream back to a string (required for the ConvertSVG overload)
                svgStream.Position = 0;
                using (StreamReader reader = new StreamReader(svgStream))
                {
                    string svgString = reader.ReadToEnd();

                    // Set up image save options for BMP format
                    var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);

                    // Define output BMP file path
                    string outputPath = "output.bmp";

                    // Convert SVG to BMP and save to file
                    Aspose.Html.Converters.Converter.ConvertSVG(svgString, "about:blank", options, outputPath);

                    Console.WriteLine($"SVG has been converted to BMP and saved to '{outputPath}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}