// Create a <filter> element, add a <feGaussianBlur> child, set stdDeviation, and append to defs, then save to filterblur.svg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal SVG document
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'></svg>";
            var svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank");

            // Create <defs> element and append to the root <svg>
            var defs = (Aspose.Html.Dom.Element)svgDoc.CreateElement("defs");
            svgDoc.DocumentElement.AppendChild(defs);

            // Create <filter> element with an id
            var filter = (Aspose.Html.Dom.Element)svgDoc.CreateElement("filter");
            filter.SetAttribute("id", "blurFilter");
            defs.AppendChild(filter);

            // Create <feGaussianBlur> element and set stdDeviation
            var blur = (Aspose.Html.Dom.Element)svgDoc.CreateElement("feGaussianBlur");
            blur.SetAttribute("stdDeviation", "5");
            filter.AppendChild(blur);

            // Save the SVG to a file
            svgDoc.Save("filterblur.svg");
            Console.WriteLine("SVG with filter saved to filterblur.svg");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}