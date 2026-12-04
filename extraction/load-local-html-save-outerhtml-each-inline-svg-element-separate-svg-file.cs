// Load supplied local HTML, save the OuterHTML of each inline svg element to a separate SVG file.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string htmlPath = "sample.html";
                if (!System.IO.File.Exists(htmlPath))
                {
                    string sampleHtml = "<html><body><svg width=\"100\" height=\"100\"><circle cx=\"50\" cy=\"50\" r=\"40\" stroke=\"green\" fill=\"yellow\"/></svg></body></html>";
                    System.IO.File.WriteAllText(htmlPath, sampleHtml);
                }

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);
                Aspose.Html.Collections.HTMLCollection svgs = document.GetElementsByTagName("svg");
                for (int i = 0; i < svgs.Length; i++)
                {
                    Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)svgs[i];
                    string markup = svgElement.OuterHTML;
                    string fileName = $"svg_{i}.svg";
                    Aspose.Html.Dom.Svg.SVGDocument svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(markup, "about:blank");
                    svgDoc.Save(fileName);
                }

                System.Console.WriteLine("SVG extraction completed.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}