// Save the edited SVGDocument using default Save method to final.svg.

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "final.svg";
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
            using (Aspose.Html.Dom.Svg.SVGDocument doc = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank"))
            {
                Aspose.Html.Collections.HTMLCollection rects = doc.GetElementsByTagName("rect");
                if (rects.Length > 0)
                {
                    Aspose.Html.Dom.Element rectElem = rects[0];
                    rectElem.SetAttribute("fill", "blue");
                }
                doc.Save(outputPath);
            }
            System.Console.WriteLine("SVG saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}