// Convert an SVG file to PNG with dark gray background and antialiasing enabled.

using System;

class Program
{
    static void Main()
    {
        try
        {
            System.String svgPath = "sample.svg";
            System.String pngPath = "output.png";

            if (!System.IO.File.Exists(svgPath))
            {
                System.String svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(svgPath, svgContent);
            }

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.BackgroundColor = System.Drawing.Color.DarkGray;
            options.UseAntialiasing = true;
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;

            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, pngPath);

            System.Console.WriteLine("SVG converted to PNG successfully: " + pngPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}