// Load a local HTML document, create an SVG polygon element using CreateElementNS, define its points, append to SVG, and record the polygon's point list.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal HTML file with an empty SVG element
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><svg width=\"200\" height=\"200\"></svg></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Load the local HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Find the SVG element in the document
            Element svgElement = document.QuerySelector("svg");
            if (svgElement == null)
            {
                Console.WriteLine("SVG element not found in the document.");
                return;
            }

            // Create a polygon element in the SVG namespace
            string svgNamespace = "http://www.w3.org/2000/svg";
            Element polygon = document.CreateElementNS(svgNamespace, "polygon");

            // Define the points for the polygon
            string pointsValue = "50,150 150,150 100,50";
            polygon.SetAttribute("points", pointsValue);

            // Append the polygon to the SVG element
            svgElement.AppendChild(polygon);

            // Record and output the polygon's point list
            string recordedPoints = polygon.GetAttribute("points");
            Console.WriteLine("Polygon points: " + recordedPoints);

            // Optionally save the modified document
            string outputPath = "modified.html";
            document.Save(outputPath);
            Console.WriteLine("Modified document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}