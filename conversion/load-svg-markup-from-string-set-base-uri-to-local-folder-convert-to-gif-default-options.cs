// Load SVG markup from a string, set base URI to local folder, and convert to GIF with default options.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string svg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
            string baseUri = Path.GetFullPath(".") + Path.DirectorySeparatorChar;
            string outputPath = Path.Combine(Path.GetFullPath("."), "output.gif");
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            Aspose.Html.Converters.Converter.ConvertSVG(svg, baseUri, options, outputPath);
            Console.WriteLine("SVG converted to GIF successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}