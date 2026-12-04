// Create a <rect> element, set fill attribute via CreateAttribute, append to root, and save to rect.svg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "rect.svg";
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"></svg>";
            using (Aspose.Html.Dom.Svg.SVGDocument doc = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank"))
            {
                Aspose.Html.Dom.Element rect = doc.CreateElement("rect");
                rect.SetAttribute("x", "10");
                rect.SetAttribute("y", "10");
                rect.SetAttribute("width", "100");
                rect.SetAttribute("height", "100");
                rect.SetAttribute("fill", "red");

                doc.DocumentElement.AppendChild(rect);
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