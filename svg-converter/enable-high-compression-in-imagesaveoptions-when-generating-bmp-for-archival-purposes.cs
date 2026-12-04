// Enable high compression in ImageSaveOptions when generating BMP for archival purposes.

using System;
using System.Drawing;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample SVG content
            string svgCode = "<svg width=\"100\" height=\"100\" xmlns=\"http://www.w3.org/2000/svg\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";

            // Write SVG to a temporary file
            string tempSvgPath = Path.Combine(Path.GetTempPath(), "sample.svg");
            File.WriteAllText(tempSvgPath, svgCode);

            // Output BMP file path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "archival.bmp");

            // Configure BMP save options
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.UseAntialiasing = true;
            options.HorizontalResolution = 400;
            options.VerticalResolution = 400;
            options.BackgroundColor = Color.AliceBlue;

            // Convert SVG to BMP
            Aspose.Html.Converters.Converter.ConvertSVG(tempSvgPath, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to BMP.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}