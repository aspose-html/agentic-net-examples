// Store the file paths of saved SVGs in a dictionary keyed by the source page URL.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Svg;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing an inline SVG
            string htmlContent = "<html><body><svg width=\"100\" height=\"100\"><circle cx=\"50\" cy=\"50\" r=\"40\" stroke=\"green\" fill=\"yellow\"/></svg></body></html>";

            // Load HTML document from string
            var htmlDoc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all SVG elements
            var svgCollection = htmlDoc.GetElementsByTagName("svg");
            var svgPaths = new Dictionary<string, string>();

            for (int i = 0; i < svgCollection.Length; i++)
            {
                // Cast node to Element to access OuterHTML
                var svgElement = svgCollection[i] as Aspose.Html.Dom.Element;
                if (svgElement == null)
                    continue;

                string svgMarkup = svgElement.OuterHTML;

                // Create SVG document from markup
                var svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(svgMarkup, "about:blank");

                // Define output file path
                string outputPath = $"svg_{i}.svg";

                // Save SVG to file
                svgDoc.Save(outputPath);

                // Store mapping (using a dummy page URL as key)
                string pageUrl = $"page_{i}";
                svgPaths[pageUrl] = Path.GetFullPath(outputPath);
            }

            // Output the stored paths
            Console.WriteLine("Saved SVG files:");
            foreach (var kvp in svgPaths)
            {
                Console.WriteLine($"{kvp.Key} -> {kvp.Value}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}