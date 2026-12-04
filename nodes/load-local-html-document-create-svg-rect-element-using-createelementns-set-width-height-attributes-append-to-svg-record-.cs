// Load a local HTML document, create an SVG rect element using CreateElementNS, set width and height attributes, append to SVG, and record the rect's dimensions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output file paths
            string documentPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal HTML file with an empty SVG if it does not exist
            if (!System.IO.File.Exists(documentPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><svg width=\"500\" height=\"500\" xmlns=\"http://www.w3.org/2000/svg\"></svg></body></html>";
                System.IO.File.WriteAllText(documentPath, sampleHtml);
            }

            // Load the local HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(documentPath);

            // Find the first SVG element in the document
            Aspose.Html.Dom.Element svgElement = doc.QuerySelector("svg");
            if (svgElement == null)
            {
                Console.WriteLine("SVG element not found in the document.");
                return;
            }

            // Create a <rect> element in the SVG namespace
            Aspose.Html.Dom.Element rectElement = doc.CreateElementNS("http://www.w3.org/2000/svg", "rect");

            // Set rectangle attributes
            rectElement.SetAttribute("x", "10");
            rectElement.SetAttribute("y", "20");
            rectElement.SetAttribute("width", "200");
            rectElement.SetAttribute("height", "100");
            rectElement.SetAttribute("fill", "red");

            // Append the rectangle to the SVG element
            svgElement.AppendChild(rectElement);

            // Record and output the rectangle's dimensions
            string width = rectElement.GetAttribute("width");
            string height = rectElement.GetAttribute("height");
            Console.WriteLine($"Rect dimensions: width={width}, height={height}");

            // Save the modified document
            doc.Save(outputPath);
            Console.WriteLine($"Modified document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}