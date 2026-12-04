// Load a local HTML document, create an SVG circle element using CreateElementNS, set its radius attribute, append to an SVG container, and record the circle's radius value.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><body><svg id=\"mySvg\" width=\"200\" height=\"200\"></svg></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var svgElement = document.QuerySelector("#mySvg") as Aspose.Html.Dom.Element;
            if (svgElement == null)
                throw new Exception("SVG container not found.");

            string svgNamespace = "http://www.w3.org/2000/svg";
            var circle = document.CreateElementNS(svgNamespace, "circle") as Aspose.Html.Dom.Element;
            circle.SetAttribute("r", "50");
            circle.SetAttribute("cx", "100");
            circle.SetAttribute("cy", "100");
            svgElement.AppendChild(circle);

            string radius = circle.GetAttribute("r");
            Console.WriteLine("Circle radius: " + radius);

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("Modified document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}