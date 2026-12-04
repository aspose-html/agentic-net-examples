// Create a <linearGradient> element, define stop colors with CreateElementNS and SetAttribute, append to defs, and save to gradient.svg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // SVG content with root element
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'></svg>";
            // Create SVG document from inline content
            var document = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank");

            // Create <defs> container
            var defs = (Aspose.Html.Dom.Element)document.CreateElementNS("http://www.w3.org/2000/svg", "defs");

            // Create <linearGradient> element
            var linearGradient = (Aspose.Html.Dom.Element)document.CreateElementNS("http://www.w3.org/2000/svg", "linearGradient");
            linearGradient.SetAttribute("id", "grad1");
            linearGradient.SetAttribute("x1", "0%");
            linearGradient.SetAttribute("y1", "0%");
            linearGradient.SetAttribute("x2", "100%");
            linearGradient.SetAttribute("y2", "0%");

            // First stop (red)
            var stop1 = (Aspose.Html.Dom.Element)document.CreateElementNS("http://www.w3.org/2000/svg", "stop");
            stop1.SetAttribute("offset", "0%");
            stop1.SetAttribute("stop-color", "red");

            // Second stop (blue)
            var stop2 = (Aspose.Html.Dom.Element)document.CreateElementNS("http://www.w3.org/2000/svg", "stop");
            stop2.SetAttribute("offset", "100%");
            stop2.SetAttribute("stop-color", "blue");

            // Assemble gradient
            linearGradient.AppendChild(stop1);
            linearGradient.AppendChild(stop2);
            defs.AppendChild(linearGradient);
            document.DocumentElement.AppendChild(defs);

            // Save to file
            document.Save("gradient.svg");
            Console.WriteLine("SVG gradient saved to gradient.svg");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}