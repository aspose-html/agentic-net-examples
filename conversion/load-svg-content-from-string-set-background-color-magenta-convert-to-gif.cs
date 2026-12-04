// Load SVG content from a string, set ImageSaveOptions.BackgroundColor to Magenta, and convert to GIF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='blue'/></svg>";
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.BackgroundColor = System.Drawing.Color.Magenta;
            string outputPath = "output.gif";
            Aspose.Html.Converters.Converter.ConvertSVG(svgContent, options, outputPath);
            Console.WriteLine("SVG converted to GIF successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}