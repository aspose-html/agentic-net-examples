// Load an SVG file and convert to TIFF using default ImageSaveOptions without any modifications.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "sample.svg";
            string tiffPath = "output.tiff";

            if (!System.IO.File.Exists(svgPath))
            {
                System.IO.File.WriteAllText(svgPath,
                    "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\">" +
                    "<rect width=\"100\" height=\"100\" fill=\"red\"/></svg>");
            }

            var options = new Aspose.Html.Saving.ImageSaveOptions(
                Aspose.Html.Rendering.Image.ImageFormat.Tiff);

            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, tiffPath);
            Console.WriteLine("SVG converted to TIFF successfully: " + tiffPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}