// Render an SVG document to DOCX using SvgRenderer and DocDevice, then write the generated DOCX file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample SVG content
            string svgContent = @"<svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
  <rect width='200' height='200' fill='lightblue'/>
  <circle cx='100' cy='100' r='80' fill='orange' stroke='black' stroke-width='2'/>
  <text x='100' y='115' font-size='30' text-anchor='middle' fill='black'>SVG</text>
</svg>";

            // Create a temporary SVG file
            string tempSvgPath = Path.Combine(Path.GetTempPath(), "sample.svg");
            File.WriteAllText(tempSvgPath, svgContent);

            // Load SVG document
            Aspose.Html.Dom.Svg.SVGDocument svgDocument = new Aspose.Html.Dom.Svg.SVGDocument(tempSvgPath);

            // Prepare DOCX rendering options
            Aspose.Html.Rendering.Doc.DocRenderingOptions docOptions = new Aspose.Html.Rendering.Doc.DocRenderingOptions();
            docOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Output DOCX file path
            string outputDocxPath = Path.Combine(Directory.GetCurrentDirectory(), "output.docx");

            // Create DOC device
            Aspose.Html.Rendering.Doc.DocDevice docDevice = new Aspose.Html.Rendering.Doc.DocDevice(docOptions, outputDocxPath);

            // Render SVG to DOCX
            Aspose.Html.Rendering.SvgRenderer renderer = new Aspose.Html.Rendering.SvgRenderer();
            renderer.Render(docDevice, svgDocument);

            Console.WriteLine("SVG has been successfully rendered to DOCX at:");
            Console.WriteLine(outputDocxPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}