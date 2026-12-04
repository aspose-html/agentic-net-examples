// Load SVG content from a string variable and convert to TIFF with Compression.CCITT3 applied.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // SVG content as a string
            string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
                                      <rect width='200' height='200' fill='lightgray'/>
                                      <circle cx='100' cy='100' r='80' fill='steelblue'/>
                                   </svg>";

            // Output TIFF file path
            string outputPath = "output.tiff";

            // Load SVG from the string (using a dummy base URI)
            var document = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank");

            // Configure image save options for TIFF with CCITT3 compression
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.Compression = Aspose.Html.Rendering.Image.Compression.CCITT3;

            // Convert SVG to TIFF
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine($"SVG has been converted to TIFF: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}