// Convert an SVG file to GIF while setting both horizontal and vertical resolution to 120 DPI for balanced detail.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            System.String inputPath = "sample.svg";
            System.String outputPath = "output.gif";

            if (!System.IO.File.Exists(inputPath))
            {
                System.String svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
                System.IO.File.WriteAllText(inputPath, svgContent);
            }

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.HorizontalResolution = 120;
            options.VerticalResolution = 120;

            Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);

            System.Console.WriteLine("SVG converted to GIF successfully: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}