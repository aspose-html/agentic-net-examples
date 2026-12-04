// Select an element by ID using QuerySelector, change its fill attribute with SetAttribute, and save to idfill.svg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect id='myShape' width='100' height='100' fill='blue'/></svg>";
            string outputPath = "idfill.svg";

            using (Aspose.Html.Dom.Svg.SVGDocument doc = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank"))
            {
                Aspose.Html.Dom.Element element = doc.QuerySelector("#myShape");
                if (element != null)
                {
                    element.SetAttribute("fill", "red");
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