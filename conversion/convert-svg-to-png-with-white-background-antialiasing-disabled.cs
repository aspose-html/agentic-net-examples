// Convert an SVG file to PNG with white background and antialiasing disabled.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "input.svg";
            string outputPath = "output.png";

            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();

            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            options.BackgroundColor = System.Drawing.Color.White;
            options.UseAntialiasing = false;

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            Console.WriteLine("SVG converted to PNG successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}