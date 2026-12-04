// Load supplied local HTML, select all inline svg elements and save their markup to separate SVG files.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file path
            string htmlPath = "sample.html";

            // Create a minimal HTML file with an inline SVG if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<html><body>
<svg width='100' height='100'>
  <circle cx='50' cy='50' r='40' stroke='green' stroke-width='4' fill='yellow' />
</svg>
<svg width='200' height='200'>
  <rect width='150' height='150' x='25' y='25' fill='blue' />
</svg>
</body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Get all inline SVG elements
            Aspose.Html.Collections.HTMLCollection svgs = document.GetElementsByTagName("svg");

            // Save each SVG markup to a separate file
            for (int i = 0; i < svgs.Length; i++)
            {
                Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)svgs[i];
                string markup = svgElement.OuterHTML;
                string fileName = $"svg_{i}.svg";

                // Create an SVGDocument from the markup and save it
                var svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(markup, "about:blank");
                svgDoc.Save(fileName);
                Console.WriteLine($"Saved SVG #{i} to '{fileName}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}