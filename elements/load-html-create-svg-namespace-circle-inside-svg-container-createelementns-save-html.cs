// Load supplied local HTML, create an SVG-namespace circle inside an SVG container using CreateElementNS, and save HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal HTML file with an SVG container if it doesn't exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><svg width=\"200\" height=\"200\" xmlns=\"http://www.w3.org/2000/svg\"></svg></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <svg> element
            Aspose.Html.Collections.HTMLCollection svgs = document.GetElementsByTagName("svg");
            if (svgs.Length == 0)
            {
                Console.WriteLine("No <svg> element found in the document.");
                return;
            }

            var svgElement = (Aspose.Html.HTMLElement)svgs[0];

            // Create a circle element in the SVG namespace
            string svgNamespace = "http://www.w3.org/2000/svg";
            var circle = document.CreateElementNS(svgNamespace, "circle");
            circle.SetAttribute("cx", "100");
            circle.SetAttribute("cy", "100");
            circle.SetAttribute("r", "80");
            circle.SetAttribute("fill", "red");

            // Append the circle to the SVG container
            svgElement.AppendChild(circle);

            // Save the modified HTML
            document.Save(outputPath);

            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}