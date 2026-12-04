// Convert SVG to BMP with ImageSaveOptions specifying custom HorizontalResolution 180 DPI and VerticalResolution 180 DPI for high-definition output.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input SVG file path and output BMP file path
            System.String documentPath = "sample.svg";
            System.String savePath = "output.bmp";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(documentPath))
            {
                System.String svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><circle cx=\"100\" cy=\"100\" r=\"80\" fill=\"green\"/></svg>";
                System.IO.File.WriteAllText(documentPath, svgContent);
            }

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);

            // Configure image save options for BMP with high resolution
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.HorizontalResolution = 180;
            options.VerticalResolution = 180;
            options.UseAntialiasing = true;

            // Convert SVG to BMP
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

            Console.WriteLine("Conversion completed successfully. BMP saved to: " + savePath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}