// Load an SVG file and convert it to PNG using ImageSaveOptions with ImageFormat.Png.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.svg";
            string outputPath = "output.png";

            if (!System.IO.File.Exists(inputPath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
                System.IO.File.WriteAllText(inputPath, svgContent);
            }

            var options = new Aspose.Html.Saving.ImageSaveOptions();
            options.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;

            Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);

            System.Console.WriteLine("SVG converted to PNG successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}