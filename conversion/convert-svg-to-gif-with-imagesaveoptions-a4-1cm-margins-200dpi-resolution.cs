// Convert SVG to GIF with ImageSaveOptions configured for A4 page size, 1 cm margins, and 200 DPI resolution.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "sample.svg";
            string outputPath = "output.gif";

            if (!File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;

            var pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Unit.FromMillimeters(210),
                Aspose.Html.Drawing.Unit.FromMillimeters(297));

            var margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Unit.FromCentimeters(1));

            var page = new Aspose.Html.Drawing.Page();
            page.Size = pageSize;
            page.Margin = margin;

            options.PageSetup.AnyPage = page;

            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine("SVG converted to GIF successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}