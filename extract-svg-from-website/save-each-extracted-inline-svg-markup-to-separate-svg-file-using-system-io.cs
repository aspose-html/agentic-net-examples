// Save each extracted inline SVG markup to a separate .svg file using System.IO.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with inline SVG elements
            string htmlContent = @"
                <html>
                    <body>
                        <h1>Sample SVGs</h1>
                        <svg width='100' height='100' xmlns='http://www.w3.org/2000/svg'>
                            <circle cx='50' cy='50' r='40' stroke='green' stroke-width='4' fill='yellow' />
                        </svg>
                        <svg width='200' height='100' xmlns='http://www.w3.org/2000/svg'>
                            <rect width='200' height='100' style='fill:blue;stroke:pink;stroke-width:5;opacity:0.5' />
                        </svg>
                    </body>
                </html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <svg> elements
            Aspose.Html.Collections.HTMLCollection svgs = document.GetElementsByTagName("svg");

            // Ensure output directory exists
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "ExtractedSvgs");
            Directory.CreateDirectory(outputDir);

            // Extract each SVG and save to a separate .svg file
            for (int i = 0; i < svgs.Length; i++)
            {
                Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)svgs[i];
                string svgMarkup = svgElement.OuterHTML;

                // Create SVGDocument from markup
                using (var svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(svgMarkup, "about:blank"))
                {
                    string fileName = $"svg_{i}.svg";
                    string outputPath = Path.Combine(outputDir, fileName);
                    svgDoc.Save(outputPath);
                    Console.WriteLine($"Saved SVG #{i} to: {outputPath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}