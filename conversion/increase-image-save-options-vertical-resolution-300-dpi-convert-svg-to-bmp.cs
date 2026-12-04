// Increase ImageSaveOptions.VerticalResolution to 300 DPI and convert an SVG file to a BMP image.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                System.String documentPath = "input.svg";
                System.String savePath = "output.bmp";

                // Create a minimal SVG file if it does not exist
                if (!System.IO.File.Exists(documentPath))
                {
                    System.IO.File.WriteAllText(documentPath,
                        "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>");
                }

                Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                options.VerticalResolution = 300;
                options.HorizontalResolution = 300;
                options.BackgroundColor = System.Drawing.Color.White;
                options.UseAntialiasing = true;

                Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);
                System.Console.WriteLine("SVG has been successfully converted to BMP.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}