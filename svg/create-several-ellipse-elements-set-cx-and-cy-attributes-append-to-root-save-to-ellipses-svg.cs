// Create several <ellipse> elements, set cx and cy attributes, append to root, and save to ellipses.svg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "ellipses.svg";
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"></svg>";

            using (Aspose.Html.Dom.Svg.SVGDocument doc = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank"))
            {
                // First ellipse
                Aspose.Html.Dom.Element ellipse1 = doc.CreateElement("ellipse");
                ellipse1.SetAttribute("cx", "50");
                ellipse1.SetAttribute("cy", "50");
                ellipse1.SetAttribute("rx", "40");
                ellipse1.SetAttribute("ry", "20");
                ellipse1.SetAttribute("fill", "red");
                doc.DocumentElement.AppendChild(ellipse1);

                // Second ellipse
                Aspose.Html.Dom.Element ellipse2 = doc.CreateElement("ellipse");
                ellipse2.SetAttribute("cx", "150");
                ellipse2.SetAttribute("cy", "100");
                ellipse2.SetAttribute("rx", "30");
                ellipse2.SetAttribute("ry", "30");
                ellipse2.SetAttribute("fill", "blue");
                doc.DocumentElement.AppendChild(ellipse2);

                // Additional ellipses can be added similarly...

                doc.Save(outputPath);
            }

            System.Console.WriteLine("SVG file saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}