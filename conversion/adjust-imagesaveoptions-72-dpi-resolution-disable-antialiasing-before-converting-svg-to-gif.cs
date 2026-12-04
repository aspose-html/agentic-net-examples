// Adjust ImageSaveOptions to use 72 DPI resolution and disable antialiasing before converting SVG to GIF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "sample.svg";
            if (!System.IO.File.Exists(svgPath))
            {
                System.IO.File.WriteAllText(svgPath,
                    "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>");
            }

            string outputPath = "output.gif";

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.HorizontalResolution = 72;
            options.VerticalResolution = 72;
            options.UseAntialiasing = false;

            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to GIF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}