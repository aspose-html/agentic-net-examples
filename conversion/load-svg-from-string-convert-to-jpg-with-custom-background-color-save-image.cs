// Load SVG from a string, convert to JPG with custom BackgroundColor, and save the image.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svg = @"<svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
                               <rect width='200' height='200' fill='red'/>
                           </svg>";

            string outputPath = "output.jpg";

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.BackgroundColor = System.Drawing.Color.AliceBlue;

            Aspose.Html.Converters.Converter.ConvertSVG(svg, "about:blank", options, outputPath);

            Console.WriteLine($"SVG has been converted and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}