// Set both horizontal and vertical resolution to 200 DPI in ImageSaveOptions before converting SVG to BMP.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output BMP paths
            System.String documentPath = "sample.svg";
            System.String savePath = "output.bmp";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(documentPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""100"" height=""100"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""100"" height=""100"" fill=""red"" />
</svg>";
                System.IO.File.WriteAllText(documentPath, svgContent);
            }

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);

            // Configure image save options with 200 DPI resolution
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;
            options.UseAntialiasing = true;

            // Convert SVG to BMP
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

            Console.WriteLine("SVG has been successfully converted to BMP at: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}