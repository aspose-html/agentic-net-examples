// Verify copyright and usage terms before reusing extracted SVG files.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file with an inline SVG
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<html><body>" +
                                    "<svg width=\"100\" height=\"100\">" +
                                    "<circle cx=\"50\" cy=\"50\" r=\"40\" fill=\"red\" />" +
                                    "</svg>" +
                                    "<svg width=\"50\" height=\"50\">" +
                                    "<rect width=\"50\" height=\"50\" fill=\"blue\" />" +
                                    "</svg>" +
                                    "</body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Get all SVG elements
            Aspose.Html.Collections.HTMLCollection svgs = document.GetElementsByTagName("svg");
            var seenMarkups = new HashSet<string>();

            for (int i = 0; i < svgs.Length; i++)
            {
                Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)svgs[i];
                string markup = svgElement.OuterHTML;

                // Ensure each unique SVG is processed only once
                if (!seenMarkups.Add(markup))
                    continue;

                // TODO: Insert verification of copyright/usage terms here
                // For demonstration, we simply proceed to save the SVG

                string outputPath = $"extracted_svg_{i}.svg";
                var svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(markup, "about:blank");
                svgDoc.Save(outputPath);
                Console.WriteLine($"Saved SVG to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}