// Create a <polygon> element, define points attribute via CreateAttribute, set value, append to document, and save to polygon.svg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "polygon.svg";
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'></svg>";

            using (Aspose.Html.Dom.Svg.SVGDocument doc = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank"))
            {
                // Create <polygon> element
                Aspose.Html.Dom.Element polygon = doc.CreateElement("polygon");

                // Create and set the points attribute
                Aspose.Html.Dom.Attr pointsAttr = doc.CreateAttribute("points");
                pointsAttr.Value = "50,150 150,150 100,50";

                // Attach attribute to the polygon element
                polygon.SetAttributeNode(pointsAttr);

                // Append polygon to the SVG root
                doc.DocumentElement.AppendChild(polygon);

                // Save the SVG document
                doc.Save(outputPath);
            }

            Console.WriteLine("SVG file saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}