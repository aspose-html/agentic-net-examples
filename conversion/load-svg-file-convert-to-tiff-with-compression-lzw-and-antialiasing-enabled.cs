// Load an SVG file and convert to TIFF with Compression.LZW and UseAntialiasing enabled.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string svgPath = "input.svg";
                string tiffPath = "output.tiff";

                using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath))
                {
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                    options.Compression = Aspose.Html.Rendering.Image.Compression.LZW;
                    options.UseAntialiasing = true;

                    Aspose.Html.Converters.Converter.ConvertSVG(document, options, tiffPath);
                }

                System.Console.WriteLine("SVG to TIFF conversion completed successfully.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}