// Convert SVG to GIF with UseAntialiasing disabled and resolution set to 96 DPI for faster processing.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            // Input SVG file path
            string svgPath = "sample.svg";
            // Output GIF file path
            string gifPath = "output.gif";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(svgPath, svgContent);
            }

            // Configure image save options for GIF
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.UseAntialiasing = false;
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;

            // Convert SVG to GIF
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, gifPath);

            Console.WriteLine("SVG successfully converted to GIF: " + gifPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}