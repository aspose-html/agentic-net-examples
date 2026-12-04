// Load an SVG file and convert to TIFF with horizontal and vertical resolution set to 72 DPI.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                System.String inputPath = "sample.svg";
                System.String outputPath = "output.tiff";

                if (!System.IO.File.Exists(inputPath))
                {
                    System.String svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                    System.IO.File.WriteAllText(inputPath, svgContent);
                }

                Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);

                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                options.Compression = Aspose.Html.Rendering.Image.Compression.None;
                options.HorizontalResolution = 72;
                options.VerticalResolution = 72;

                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

                System.Console.WriteLine("Conversion completed. Output saved to " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}