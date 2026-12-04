// Render SVG to BMP with a custom horizontal resolution of 150 DPI and default vertical resolution.

using System;

class Program
{
    static void Main()
    {
        try
        {
            System.String documentPath = "sample.svg";
            System.String savePath = "output.bmp";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(documentPath))
            {
                System.String svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
                System.IO.File.WriteAllText(documentPath, svgContent);
            }

            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.HorizontalResolution = 150; // Set custom horizontal DPI

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

            System.Console.WriteLine("SVG has been rendered to BMP successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}