// Detect and skip duplicate SVG markup by comparing OuterHTML strings before writing files.

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string htmlContent = "<html><body>" +
                    "<svg width=\"100\" height=\"100\"><circle cx=\"50\" cy=\"50\" r=\"40\" stroke=\"black\" stroke-width=\"3\" fill=\"red\" /></svg>" +
                    "<div>Some text</div>" +
                    "<svg width=\"100\" height=\"100\"><circle cx=\"50\" cy=\"50\" r=\"40\" stroke=\"black\" stroke-width=\"3\" fill=\"red\" /></svg>" +
                    "<svg width=\"50\" height=\"50\"><rect width=\"50\" height=\"50\" style=\"fill:blue\"/></svg>" +
                    "</body></html>";

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
                Aspose.Html.Collections.HTMLCollection svgs = document.GetElementsByTagName("svg");
                System.Collections.Generic.HashSet<string> seenMarkups = new System.Collections.Generic.HashSet<string>();

                int fileIndex = 0;
                for (int i = 0; i < svgs.Length; i++)
                {
                    Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)svgs[i];
                    string markup = svgElement.OuterHTML;
                    if (!seenMarkups.Add(markup))
                    {
                        continue;
                    }

                    string outputPath = $"svg_{fileIndex}.svg";
                    fileIndex++;

                    Aspose.Html.Dom.Svg.SVGDocument svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(markup, "about:blank");
                    svgDoc.Save(outputPath);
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