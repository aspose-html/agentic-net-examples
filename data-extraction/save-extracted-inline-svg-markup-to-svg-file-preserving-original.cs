// Save each extracted inline SVG markup to a .svg file preserving original markup.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = @"
                <html>
                    <body>
                        <h1>Sample SVGs</h1>
                        <svg width='100' height='100' xmlns='http://www.w3.org/2000/svg'>
                            <circle cx='50' cy='50' r='40' stroke='green' stroke-width='4' fill='yellow' />
                        </svg>
                        <p>Another SVG below:</p>
                        <svg width='200' height='100' xmlns='http://www.w3.org/2000/svg'>
                            <rect width='200' height='100' style='fill:blue;stroke:pink;stroke-width:5;opacity:0.5' />
                        </svg>
                    </body>
                </html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var svgs = document.GetElementsByTagName("svg");
            for (int i = 0; i < svgs.Length; i++)
            {
                var svgElement = (Aspose.Html.HTMLElement)svgs[i];
                string markup = svgElement.OuterHTML;
                string fileName = $"svg_{i}.svg";
                var svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(markup, "about:blank");
                svgDoc.Save(fileName);
            }
            System.Console.WriteLine("SVG extraction completed.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}