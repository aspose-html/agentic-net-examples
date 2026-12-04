// Convert an SVG file to PNG with yellow background, save as yellow_bg.png.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal SVG file
            string sourcePath = "sample.svg";
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><circle cx=\"50\" cy=\"50\" r=\"40\" fill=\"red\"/></svg>";
            File.WriteAllText(sourcePath, svgContent);

            // Set conversion options with yellow background
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;
            options.BackgroundColor = System.Drawing.Color.Yellow;
            options.UseAntialiasing = true;

            // Convert SVG to PNG
            string baseUri = ".";
            string outputPath = "yellow_bg.png";
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, baseUri, options, outputPath);

            Console.WriteLine("Conversion completed: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}