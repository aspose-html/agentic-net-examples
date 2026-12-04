// Load SVG from file, set PageSetup margins to 2 cm, and convert to GIF for precise layout.

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path and output GIF path
            string documentPath = "sample.svg";
            string savePath = "output.gif";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(documentPath))
            {
                System.IO.File.WriteAllText(documentPath,
                    "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>");
            }

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);

            // Prepare image save options for GIF format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

            // Define page size (pixels) and margins (2 cm on each side)
            Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(800, 600);
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Unit.FromCentimeters(2));
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;

            // Convert SVG to GIF with the specified layout
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

            System.Console.WriteLine("SVG successfully converted to GIF: " + savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}