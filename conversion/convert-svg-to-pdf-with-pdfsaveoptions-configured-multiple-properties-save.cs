// Convert an SVG file to PDF using a PdfSaveOptions object configured with multiple properties and save.

namespace AsposeHtmlSvgToPdfExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Define input and output paths
                string sourcePath = "sample.svg";
                string outputPath = "output.pdf";

                // Create a minimal SVG file
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"blue\"/></svg>";
                System.IO.File.WriteAllText(sourcePath, svgContent);

                // Load the SVG document
                using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(sourcePath))
                {
                    // Configure PDF save options
                    Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

                    // JPEG quality for images embedded in PDF
                    options.JpegQuality = 80;

                    // Background color of the PDF page
                    options.BackgroundColor = System.Drawing.Color.LightGray;

                    // Page size (A4) and margins
                    Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(595, 842);
                    Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(20, 20, 20, 20);
                    Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);
                    options.PageSetup.AnyPage = page;

                    // CSS media type
                    options.Css.MediaType = Aspose.Html.Rendering.MediaType.Screen;

                    // Perform the conversion
                    Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
                }

                System.Console.WriteLine("SVG successfully converted to PDF.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}