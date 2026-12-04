// Convert SVG to GIF with ImageSaveOptions configured to use antialiasing and a page size of A4 for standard documents.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "sample.svg";
            string outputPath = "output.gif";

            if (!System.IO.File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(svgPath, svgContent);
            }

            var document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.UseAntialiasing = true;
            options.PageSetup.AnyPage.Size = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Unit.FromMillimeters(210),
                Aspose.Html.Drawing.Unit.FromMillimeters(297));

            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine("SVG converted to GIF successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}