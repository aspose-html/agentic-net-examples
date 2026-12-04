// Convert SVG to GIF and set ImageSaveOptions.UseAntialiasing to true for smoother edge rendering.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "sample.svg";
            string outputPath = "output.gif";

            if (!System.IO.File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><circle cx=\"50\" cy=\"50\" r=\"40\" stroke=\"green\" stroke-width=\"4\" fill=\"yellow\" /></svg>";
                System.IO.File.WriteAllText(svgPath, svgContent);
            }

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.UseAntialiasing = true;

            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            System.Console.WriteLine("SVG has been successfully converted to GIF.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}