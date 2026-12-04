// Create a <mask> element, add a rectangle child, set maskUnits, and append to defs, then save to mask.svg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg'></svg>";
            using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank"))
            {
                Aspose.Html.Dom.Element defs = (Aspose.Html.Dom.Element)document.CreateElement("defs");

                Aspose.Html.Dom.Element mask = (Aspose.Html.Dom.Element)document.CreateElement("mask");
                mask.SetAttribute("id", "myMask");
                mask.SetAttribute("maskUnits", "userSpaceOnUse");

                Aspose.Html.Dom.Element rect = (Aspose.Html.Dom.Element)document.CreateElement("rect");
                rect.SetAttribute("x", "0");
                rect.SetAttribute("y", "0");
                rect.SetAttribute("width", "100");
                rect.SetAttribute("height", "100");
                rect.SetAttribute("fill", "white");

                mask.AppendChild(rect);
                defs.AppendChild(mask);

                Aspose.Html.Dom.Element root = document.DocumentElement;
                root.AppendChild(defs);

                string outputPath = "mask.svg";
                document.Save(outputPath);
            }

            Console.WriteLine("SVG mask saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}