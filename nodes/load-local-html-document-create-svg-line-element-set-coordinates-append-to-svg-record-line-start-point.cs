// Load a local HTML document, create an SVG line element using CreateElementNS, set its coordinates, append to SVG, and record the line's start point.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare input and output file paths
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");

            // Create a minimal HTML file with an SVG element if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><svg width=\"200\" height=\"200\"></svg></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Find the existing SVG element
            Element svgElement = document.QuerySelector("svg");
            if (svgElement == null)
            {
                Console.WriteLine("SVG element not found in the document.");
                return;
            }

            // Create an SVG line element using the SVG namespace
            string svgNamespace = "http://www.w3.org/2000/svg";
            Element lineElement = document.CreateElementNS(svgNamespace, "line");

            // Set line coordinates
            lineElement.SetAttribute("x1", "10");
            lineElement.SetAttribute("y1", "20");
            lineElement.SetAttribute("x2", "150");
            lineElement.SetAttribute("y2", "180");
            lineElement.SetAttribute("stroke", "black");
            lineElement.SetAttribute("stroke-width", "2");

            // Append the line to the SVG element
            svgElement.AppendChild(lineElement);

            // Record the line's start point
            string startX = lineElement.GetAttribute("x1");
            string startY = lineElement.GetAttribute("y1");
            Console.WriteLine($"Line start point: ({startX}, {startY})");

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}