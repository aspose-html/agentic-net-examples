// Convert an SVG file to PNG with magenta background, 250 DPI resolution, save as magenta_250dpi.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            System.String sourcePath = "sample.svg";
            System.String outputPath = "magenta_250dpi.png";

            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(sourcePath,
                    "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='blue'/></svg>");
            }

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.HorizontalResolution = 250;
            options.VerticalResolution = 250;
            options.BackgroundColor = System.Drawing.Color.Magenta;
            options.UseAntialiasing = true;

            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            System.Console.WriteLine("SVG converted to PNG with magenta background at 250 DPI.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}