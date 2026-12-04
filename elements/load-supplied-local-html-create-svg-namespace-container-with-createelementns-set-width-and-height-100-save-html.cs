// Load supplied local HTML, create an SVG-namespace svg container with CreateElementNS, set width and height to 100, and save HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "result.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var svgElement = (Aspose.Html.HTMLElement)document.CreateElementNS("http://www.w3.org/2000/svg", "svg");
            svgElement.SetAttribute("width", "100");
            svgElement.SetAttribute("height", "100");

            document.Body.AppendChild(svgElement);

            document.Save(outputPath);
            Console.WriteLine($"HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}