// Apply PageSetup with custom page size Legal and margins 0.3 in, then convert SVG to BMP for legal document size.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path (create a minimal sample if it does not exist)
            string documentPath = "sample.svg";
            if (!File.Exists(documentPath))
            {
                string sampleSvg = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <rect width='200' height='200' fill='lightblue'/>
  <circle cx='100' cy='100' r='80' fill='orange'/>
</svg>";
                File.WriteAllText(documentPath, sampleSvg);
            }

            // Output BMP file path
            string savePath = "output.bmp";
            string outputFolder = Path.GetDirectoryName(Path.GetFullPath(savePath));
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Load SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);

            // Define legal page size (8.5in x 14in) in points (1in = 72pt)
            Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(612, 1008);

            // Define margins of 0.3 inches
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Unit.FromInches(0.3));

            // Create page setup
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);

            // Configure image save options for BMP
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.PageSetup.AnyPage = page;

            // Convert SVG to BMP with the specified page setup
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

            Console.WriteLine($"SVG has been converted to BMP and saved to '{savePath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}