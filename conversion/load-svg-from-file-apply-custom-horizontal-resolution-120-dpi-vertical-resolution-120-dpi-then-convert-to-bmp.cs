// Load SVG from file, apply ImageSaveOptions with custom HorizontalResolution 120 DPI and VerticalResolution 120 DPI, then convert to BMP.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG file path
            System.String documentPath = "sample.svg";
            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(documentPath))
            {
                System.String svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""100"" height=""100"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""50"" cy=""50"" r=""40"" stroke=""green"" stroke-width=""4"" fill=""yellow"" />
</svg>";
                System.IO.File.WriteAllText(documentPath, svgContent);
            }

            // Define output BMP file path
            System.String savePath = "output.bmp";

            // Load SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);

            // Configure image save options for BMP with custom resolution
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.HorizontalResolution = 120;
            options.VerticalResolution = 120;

            // Convert SVG to BMP
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

            System.Console.WriteLine("SVG has been successfully converted to BMP at: " + savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}