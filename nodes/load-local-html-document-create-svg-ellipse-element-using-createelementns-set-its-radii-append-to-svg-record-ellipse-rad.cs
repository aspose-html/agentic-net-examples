// Load a local HTML document, create an SVG ellipse element using CreateElementNS, set its radii, append to SVG, and record the ellipse's radii values.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal HTML file with an empty SVG if it doesn't exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><svg width=\"200\" height=\"200\" xmlns=\"http://www.w3.org/2000/svg\"></svg></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Locate the SVG element
            var svgElement = document.QuerySelector("svg");
            if (svgElement == null)
            {
                Console.WriteLine("SVG element not found in the document.");
                return;
            }

            // Create an ellipse element in the SVG namespace
            string svgNamespace = "http://www.w3.org/2000/svg";
            var ellipse = document.CreateElementNS(svgNamespace, "ellipse");

            // Set ellipse attributes (radii and optional styling)
            ellipse.SetAttribute("rx", "50");
            ellipse.SetAttribute("ry", "30");
            ellipse.SetAttribute("cx", "100");
            ellipse.SetAttribute("cy", "100");
            ellipse.SetAttribute("fill", "red");

            // Append the ellipse to the SVG element
            svgElement.AppendChild(ellipse);

            // Record and output the radii values
            string recordedRx = ellipse.GetAttribute("rx");
            string recordedRy = ellipse.GetAttribute("ry");
            Console.WriteLine($"Ellipse radii recorded: rx={recordedRx}, ry={recordedRy}");

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}