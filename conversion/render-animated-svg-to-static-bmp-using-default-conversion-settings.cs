// Render an animated SVG as a static BMP image using default conversion settings.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

public class Program
{
    public static void Main()
    {
        try
        {
            string sourcePath = "sample.svg";
            string outputPath = "output.bmp";

            if (!File.Exists(sourcePath))
            {
                string svgContent = "<svg width=\"100\" height=\"100\" xmlns=\"http://www.w3.org/2000/svg\"><circle cx=\"50\" cy=\"50\" r=\"40\" fill=\"red\"><animate attributeName=\"r\" from=\"10\" to=\"40\" dur=\"1s\" repeatCount=\"indefinite\"/></circle></svg>";
                File.WriteAllText(sourcePath, svgContent);
            }

            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);
            Console.WriteLine("SVG converted to BMP successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}