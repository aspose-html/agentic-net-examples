// Configure PageSetup page size to Letter and margins to 0.5 in, then convert SVG to BMP.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample SVG file
            string svgPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.svg");
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""100"" cy=""100"" r=""80"" fill=""green"" stroke=""black"" stroke-width=""2""/>
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Output BMP path
            string bmpPath = Path.Combine(Directory.GetCurrentDirectory(), "output.bmp");

            // Load SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Configure image save options with BMP format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);

            // Set page size to Letter (8.5in x 11in) and margins to 0.5in
            Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(816, 1056); // 96 DPI * inches
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Unit.FromInches(0.5));
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;

            // Convert SVG to BMP
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, bmpPath);

            Console.WriteLine("SVG has been successfully converted to BMP at:");
            Console.WriteLine(bmpPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}