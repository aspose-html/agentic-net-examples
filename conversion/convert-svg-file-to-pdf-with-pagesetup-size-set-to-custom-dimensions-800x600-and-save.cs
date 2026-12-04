// Convert an SVG file to PDF with PageSetup size set to custom dimensions 800x600 and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output PDF paths
            string inputPath = "sample.svg";
            string outputPath = "output.pdf";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""800"" height=""600"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""800"" height=""600"" fill=""lightblue"" />
  <circle cx=""400"" cy=""300"" r=""100"" fill=""orange"" />
  <text x=""400"" y=""320"" font-size=""30"" text-anchor=""middle"" fill=""black"">Sample SVG</text>
</svg>";
                System.IO.File.WriteAllText(inputPath, svgContent);
            }

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);

            // Create SVG renderer
            Aspose.Html.Rendering.SvgRenderer renderer = new Aspose.Html.Rendering.SvgRenderer();

            // Set PDF rendering options with custom page size 800x600
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 600));

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Render SVG to PDF
            renderer.Render(device, document);

            // Optionally dispose the device (not strictly required)
            device.Dispose();

            Console.WriteLine("SVG has been successfully converted to PDF: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}