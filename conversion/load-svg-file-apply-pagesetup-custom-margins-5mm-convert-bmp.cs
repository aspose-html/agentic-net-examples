// Load SVG from file, apply PageSetup with custom margins of 5 mm, and convert to BMP.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string documentPath = "sample.svg";
                if (!System.IO.File.Exists(documentPath))
                {
                    string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";
                    System.IO.File.WriteAllText(documentPath, svgContent);
                }

                string savePath = "output.bmp";

                Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);

                Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(800, 600);
                Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Unit.FromMillimeters(5));
                Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);

                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                options.PageSetup.AnyPage = page;

                Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

                Console.WriteLine("SVG converted to BMP successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}