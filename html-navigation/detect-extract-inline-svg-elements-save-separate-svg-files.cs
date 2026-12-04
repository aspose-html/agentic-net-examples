// Detect and extract all inline SVG elements and save them as separate .svg files.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = @"<html><body>
                <svg width='100' height='100'>
                    <circle cx='50' cy='50' r='40' stroke='green' fill='yellow'/>
                </svg>
                <p>Some text here.</p>
                <svg width='50' height='50'>
                    <rect width='50' height='50' style='fill:blue;'/>
                </svg>
            </body></html>";

            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var svgs = document.GetElementsByTagName("svg");
            var seenMarkups = new System.Collections.Generic.HashSet<string>();

            for (int i = 0; i < svgs.Length; i++)
            {
                var svgElement = (Aspose.Html.HTMLElement)svgs[i];
                string markup = svgElement.OuterHTML;

                if (!seenMarkups.Add(markup))
                    continue;

                string fileName = $"svg_{i}.svg";
                var svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(markup, "about:blank");
                svgDoc.Save(fileName);
                Console.WriteLine($"Saved SVG #{i} to {fileName}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}