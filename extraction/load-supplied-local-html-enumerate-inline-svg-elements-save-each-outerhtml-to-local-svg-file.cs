// Load supplied local HTML, enumerate inline svg elements and save each OuterHTML to a local SVG file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom.Svg;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input HTML file path
            string htmlPath = "input.html";

            // Create a minimal HTML file with an inline SVG if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<html><body>
<svg width=""100"" height=""100"">
  <circle cx=""50"" cy=""50"" r=""40"" stroke=""black"" stroke-width=""3"" fill=""red"" />
</svg>
<svg width=""200"" height=""200"">
  <rect width=""200"" height=""200"" style=""fill:blue;stroke-width:3;stroke:black"" />
</svg>
</body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Get all inline SVG elements
            Aspose.Html.Collections.HTMLCollection svgs = document.GetElementsByTagName("svg");

            // Enumerate and save each SVG to a separate file
            for (int i = 0; i < svgs.Length; i++)
            {
                Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)svgs[i];
                string markup = svgElement.OuterHTML;
                string fileName = $"svg_{i}.svg";

                // Create an SVGDocument from the markup and save it
                SVGDocument svgDoc = new SVGDocument(markup, "about:blank");
                svgDoc.Save(fileName);
                Console.WriteLine($"Saved SVG #{i} to '{fileName}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}