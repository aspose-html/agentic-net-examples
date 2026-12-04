// Load supplied local HTML, save each inline svg element to an InlineSVG folder.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input HTML file path (replace with your actual file if needed)
            string htmlPath = "input.html";

            // Ensure the input file exists; create a minimal sample if it does not
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<h1>Example</h1>
<svg width=""100"" height=""100"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""50"" cy=""50"" r=""40"" stroke=""green"" stroke-width=""4"" fill=""yellow"" />
</svg>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" style=""fill:blue;stroke:pink;stroke-width:5;opacity:0.5"" />
</svg>
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Find all inline SVG elements
            Aspose.Html.Collections.NodeList svgElements = document.QuerySelectorAll("svg");

            // Prepare output folder
            string outputFolder = "InlineSVG";
            Directory.CreateDirectory(outputFolder);

            // Extract and save each SVG
            for (int i = 0; i < svgElements.Length; i++)
            {
                Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)svgElements[i];
                string svgMarkup = svgElement.OuterHTML;

                // Create an SVGDocument from the markup
                Aspose.Html.Dom.Svg.SVGDocument svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(svgMarkup, "about:blank");

                // Build a file name for the SVG
                string fileName = $"svg_{i}.svg";
                string filePath = Path.Combine(outputFolder, fileName);

                // Save the SVG file
                svgDoc.Save(filePath);
            }

            // Optionally, save the modified HTML (unchanged in this example)
            string outputHtmlPath = "output.html";
            document.Save(outputHtmlPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}