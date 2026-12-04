// Convert an SVG file to JPG with low resolution 72 DPI and UseAntialiasing disabled, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "input.svg";
            string outputPath = "output.jpg";

            if (!System.IO.File.Exists(svgPath))
            {
                System.IO.File.WriteAllText(svgPath, "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>");
            }

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.HorizontalResolution = 72;
            options.VerticalResolution = 72;
            options.UseAntialiasing = false;

            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            System.Console.WriteLine("SVG converted to JPG successfully.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}