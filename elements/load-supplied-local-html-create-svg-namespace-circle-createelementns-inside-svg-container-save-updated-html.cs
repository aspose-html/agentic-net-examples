// Load supplied local HTML, create an SVG-namespace circle with CreateElementNS inside an svg container, and save the updated HTML.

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

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create an SVG element with namespace
            Aspose.Html.Dom.Element svgElement = (Aspose.Html.Dom.Element)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "svg");
            svgElement.SetAttribute("width", "200");
            svgElement.SetAttribute("height", "200");

            // Create a circle element inside the SVG namespace
            Aspose.Html.Dom.Element circleElement = (Aspose.Html.Dom.Element)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "circle");
            circleElement.SetAttribute("cx", "100");
            circleElement.SetAttribute("cy", "100");
            circleElement.SetAttribute("r", "80");
            circleElement.SetAttribute("fill", "red");

            // Append the circle to the SVG container
            svgElement.AppendChild(circleElement);

            // Append the SVG container to the document body
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)document.Body;
            body.AppendChild(svgElement);

            // Save the updated HTML document
            document.Save(outputPath);

            Console.WriteLine($"HTML document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}