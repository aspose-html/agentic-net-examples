// Select all <text> nodes using GetElementsByTagName, change font-size attribute, and save to textsize.svg.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file with SVG <text> elements
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<body>
<svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
<text x='10' y='20'>Hello</text>
<text x='10' y='50'>World</text>
</svg>
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Select all <text> nodes
            Aspose.Html.Collections.HTMLCollection texts = document.GetElementsByTagName("text");

            // Change font-size attribute
            for (int i = 0; i < texts.Length; i++)
            {
                Aspose.Html.HTMLElement textElement = (Aspose.Html.HTMLElement)texts[i];
                textElement.SetAttribute("font-size", "24px");
            }

            // Get the <svg> element (assumes there is at least one)
            Aspose.Html.Collections.HTMLCollection svgs = document.GetElementsByTagName("svg");
            if (svgs.Length > 0)
            {
                Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)svgs[0];
                string outputPath = "textsize.svg";
                File.WriteAllText(outputPath, svgElement.OuterHTML);
                Console.WriteLine($"Modified SVG saved to '{outputPath}'.");
            }
            else
            {
                Console.WriteLine("No <svg> element found in the document.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}