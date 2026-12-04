// Convert an SVG file to PNG with cyan background and antialiasing disabled, save as cyan_noaa.png.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "sample.svg";
            string outputPath = "cyan_noaa.png";

            if (!File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            ImageSaveOptions options = new ImageSaveOptions();
            options.BackgroundColor = Color.Cyan;
            options.UseAntialiasing = false;

            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);
            Console.WriteLine("SVG converted to PNG with cyan background (antialiasing disabled): " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}