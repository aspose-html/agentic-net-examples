// Load supplied local HTML, create an SVG-namespace svg container with a viewBox using CreateElementNS, and save HTML.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input and output file paths
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create an SVG element with a viewBox attribute
            string svgNamespace = "http://www.w3.org/2000/svg";
            var svgElement = document.CreateElementNS(svgNamespace, "svg");
            svgElement.SetAttribute("viewBox", "0 0 100 100");
            svgElement.SetAttribute("width", "200");
            svgElement.SetAttribute("height", "200");

            // (Optional) Add a simple shape inside the SVG
            var circle = document.CreateElementNS(svgNamespace, "circle");
            circle.SetAttribute("cx", "50");
            circle.SetAttribute("cy", "50");
            circle.SetAttribute("r", "40");
            circle.SetAttribute("stroke", "black");
            circle.SetAttribute("stroke-width", "3");
            circle.SetAttribute("fill", "red");
            svgElement.AppendChild(circle);

            // Append the SVG to the document body
            document.Body.AppendChild(svgElement);

            // Save the modified HTML
            document.Save(outputPath);

            Console.WriteLine($"Modified HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}