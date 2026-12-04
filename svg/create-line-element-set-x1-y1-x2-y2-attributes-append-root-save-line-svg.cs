// Create a <line> element, set x1, y1, x2, y2 attributes, append to root, and save to line.svg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "line.svg";
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'></svg>";

            using (Aspose.Html.Dom.Svg.SVGDocument doc = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank"))
            {
                Aspose.Html.Dom.Element line = doc.CreateElement("line");
                line.SetAttribute("x1", "10");
                line.SetAttribute("y1", "10");
                line.SetAttribute("x2", "190");
                line.SetAttribute("y2", "190");
                line.SetAttribute("stroke", "black");

                doc.DocumentElement.AppendChild(line);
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