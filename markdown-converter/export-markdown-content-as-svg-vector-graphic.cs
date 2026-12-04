// Export Markdown content as an SVG vector graphic by passing SvgSaveOptions to ConvertHTML.

using System;
using System.IO;
using System.Security;

class Program
{
    static void Main()
    {
        try
        {
            // Markdown content to be exported as SVG
            string markdown = "# Hello World\nThis is **markdown**.";

            // Prepare SVG markup with the markdown text
            string escapedMarkdown = SecurityElement.Escape(markdown);
            string svgMarkup = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"500\" height=\"200\"><text x=\"10\" y=\"30\" font-family=\"Arial\" font-size=\"16\" fill=\"black\">{escapedMarkdown}</text></svg>";

            // Temporary SVG file path
            string tempSvgPath = Path.Combine(Path.GetTempPath(), "temp_input.svg");
            File.WriteAllText(tempSvgPath, svgMarkup);

            // Load the SVG document
            Aspose.Html.Dom.Svg.SVGDocument svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(tempSvgPath);

            // Define SVG save options
            Aspose.Html.Dom.Svg.Saving.SVGSaveOptions options = new Aspose.Html.Dom.Svg.Saving.SVGSaveOptions();

            // Output SVG file path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "markdown_output.svg");

            // Save the SVG document with the specified options
            svgDoc.Save(outputPath, options);

            Console.WriteLine($"Markdown exported to SVG successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}