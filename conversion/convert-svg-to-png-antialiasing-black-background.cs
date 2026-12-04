// Convert an SVG file to PNG with antialiasing enabled and black background, save as black_aa.png.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.svg";
            string outputPath = "black_aa.png";

            if (!File.Exists(sourcePath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><circle cx='100' cy='100' r='80' fill='red'/></svg>";
                File.WriteAllText(sourcePath, svgContent);
            }

            var options = new Aspose.Html.Saving.ImageSaveOptions();
            options.UseAntialiasing = true;
            options.BackgroundColor = System.Drawing.Color.Black;
            options.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;

            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);
            Console.WriteLine("SVG converted to PNG with antialiasing and black background: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}