// Load SVG content from a string, convert to JPG with default options, and save the image.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgContent = "<svg width=\"200\" height=\"200\" xmlns=\"http://www.w3.org/2000/svg\"><rect width=\"200\" height=\"200\" fill=\"blue\"/></svg>";
            string outputPath = "output.jpg";

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            Aspose.Html.Converters.Converter.ConvertSVG(svgContent, "about:blank", options, outputPath);

            Console.WriteLine($"SVG has been converted and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}