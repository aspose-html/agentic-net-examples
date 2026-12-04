// Clone a <g> group node, add a transform attribute, insert before original, and save to transformedg.svg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "transformedg.svg";
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg'><g id='original'><rect width='100' height='100' fill='red'/></g></svg>";

            using (Aspose.Html.Dom.Svg.SVGDocument doc = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank"))
            {
                Aspose.Html.HTMLElement gElement = (Aspose.Html.HTMLElement)doc.QuerySelector("g");
                if (gElement != null)
                {
                    Aspose.Html.Dom.Node clonedNode = gElement.CloneNode(true);
                    Aspose.Html.Dom.Svg.SVGElement clonedG = (Aspose.Html.Dom.Svg.SVGElement)clonedNode;
                    clonedG.SetAttribute("transform", "translate(10,20)");
                    gElement.ParentNode.InsertBefore(clonedG, gElement);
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