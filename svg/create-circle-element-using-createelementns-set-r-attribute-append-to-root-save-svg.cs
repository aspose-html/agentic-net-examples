// Create a <circle> element using CreateElementNS, set its r attribute, append to root, and save to circle.svg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "circle.svg";
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"></svg>";

            using (Aspose.Html.Dom.Svg.SVGDocument doc = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank"))
            {
                Aspose.Html.Dom.Element circle = doc.CreateElementNS("http://www.w3.org/2000/svg", "circle");
                circle.SetAttribute("cx", "100");
                circle.SetAttribute("cy", "100");
                circle.SetAttribute("r", "80");
                circle.SetAttribute("fill", "red");

                doc.DocumentElement.AppendChild(circle);
                doc.Save(outputPath);
                Console.WriteLine("SVG saved to " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}