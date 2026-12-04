// Load supplied local HTML, extract its inline svg elements to uniquely named local SVG files, and save the files using incrementing indexes for duplicate names.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            // Input HTML file path
            string inputPath = "sample.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><h1>Sample</h1>" +
                                    "<svg width=\"100\" height=\"100\"><circle cx=\"50\" cy=\"50\" r=\"40\" stroke=\"black\" stroke-width=\"3\" fill=\"red\" /></svg>" +
                                    "<svg width=\"50\" height=\"50\"><rect width=\"50\" height=\"50\" style=\"fill:blue;\"/></svg>" +
                                    "</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all inline SVG elements
            Aspose.Html.Collections.HTMLCollection svgs = document.GetElementsByTagName("svg");

            // Track already processed SVG markup to avoid duplicates
            System.Collections.Generic.HashSet<string> seenMarkups = new System.Collections.Generic.HashSet<string>();

            for (int i = 0; i < svgs.Length; i++)
            {
                Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)svgs[i];
                string markup = svgElement.OuterHTML;

                // Skip duplicate SVG markup
                if (!seenMarkups.Add(markup))
                    continue;

                // Generate a unique file name
                string fileName = $"svg_{i}.svg";

                // Create an SVGDocument from the markup and save it
                Aspose.Html.Dom.Svg.SVGDocument svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(markup, "about:blank");
                svgDoc.Save(fileName);

                Console.WriteLine($"Saved SVG to {fileName}");
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}