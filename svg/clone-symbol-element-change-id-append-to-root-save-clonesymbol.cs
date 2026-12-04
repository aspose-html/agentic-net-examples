// Clone a <symbol> element with CloneNode(true), change its id, append to root, and save to clonesymbol.svg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg'><symbol id='original'><rect width='100' height='100' fill='red'/></symbol></svg>";
            string outputPath = "clonesymbol.svg";

            using (Aspose.Html.Dom.Svg.SVGDocument doc = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank"))
            {
                Aspose.Html.Dom.Element symbol = doc.QuerySelector("symbol");
                if (symbol != null)
                {
                    Aspose.Html.Dom.Node clonedNode = symbol.CloneNode(true);
                    Aspose.Html.Dom.Element clonedElement = (Aspose.Html.Dom.Element)clonedNode;
                    clonedElement.SetAttribute("id", "cloned");
                    doc.DocumentElement.AppendChild(clonedElement);
                }

                doc.Save(outputPath);
            }

            Console.WriteLine("SVG saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}