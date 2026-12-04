// Using supplied local HTML, convert an SVGDocument to PNG images using the documented default format using Converter.ConvertSVG with ImageSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file containing an SVG element
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<body>
    <h1>Sample SVG</h1>
    <svg width=""100"" height=""100"" xmlns=""http://www.w3.org/2000/svg"">
        <circle cx=""50"" cy=""50"" r=""40"" stroke=""green"" stroke-width=""4"" fill=""yellow"" />
    </svg>
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            var htmlDoc = new Aspose.Html.HTMLDocument(htmlPath);

            // Find the first SVG element
            var svgs = htmlDoc.GetElementsByTagName("svg");
            if (svgs.Length == 0)
                throw new Exception("No SVG element found in the HTML document.");

            var svgElement = svgs[0] as Aspose.Html.Dom.Element;
            if (svgElement == null)
                throw new Exception("Failed to cast SVG element.");

            // Extract SVG markup
            string svgContent = svgElement.OuterHTML;

            // Save SVG content to a temporary file
            string tempSvgPath = "temp.svg";
            File.WriteAllText(tempSvgPath, svgContent);

            // Prepare image save options (default format is PNG)
            var options = new Aspose.Html.Saving.ImageSaveOptions();

            // Output PNG file path
            string outputPath = "output.png";

            // Convert SVG to PNG
            Aspose.Html.Converters.Converter.ConvertSVG(tempSvgPath, options, outputPath);

            Console.WriteLine($"SVG has been converted to PNG: {outputPath}");

            // Clean up temporary SVG file
            if (File.Exists(tempSvgPath))
                File.Delete(tempSvgPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}