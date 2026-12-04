// Convert an SVG file to PNG with 72 DPI resolution and red background.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path
            System.String inputPath = "input.svg";
            // Output PNG file path
            System.String outputPath = "output.png";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"blue\"/></svg>";
                System.IO.File.WriteAllText(inputPath, svgContent);
            }

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);

            // Configure image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.HorizontalResolution = 72;
            options.VerticalResolution = 72;
            options.BackgroundColor = System.Drawing.Color.Red;
            options.UseAntialiasing = true;

            // Convert SVG to PNG
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to PNG at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}