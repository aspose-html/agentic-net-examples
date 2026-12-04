// Generate a summary CSV file that lists source page URL, SVG type (inline or external), and saved file name.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom.Svg;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Source page URL
            string sourceUrl = "https://example.com";

            // Load the HTML document from the URL
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourceUrl);

            // Prepare CSV summary file
            using (StreamWriter csvWriter = new StreamWriter("svg_summary.csv", false))
            {
                csvWriter.WriteLine("SourcePageUrl,SvgType,FileName");

                // Process inline SVG elements
                HTMLCollection inlineSvgs = document.GetElementsByTagName("svg");
                for (int i = 0; i < inlineSvgs.Length; i++)
                {
                    Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)inlineSvgs[i];
                    string svgContent = svgElement.OuterHTML;
                    string fileName = $"inline_{i}.svg";

                    // Load inline SVG content into SVGDocument
                    SVGDocument svgDoc = new SVGDocument(svgContent, "about:blank");
                    svgDoc.Save(fileName);

                    csvWriter.WriteLine($"{sourceUrl},inline,{fileName}");
                }

                // Process external SVG references (e.g., <img src="...svg">)
                HTMLCollection imgElements = document.GetElementsByTagName("img");
                int externalIndex = 0;
                for (int i = 0; i < imgElements.Length; i++)
                {
                    Aspose.Html.HTMLElement imgElement = (Aspose.Html.HTMLElement)imgElements[i];
                    string src = imgElement.GetAttribute("src");
                    if (string.IsNullOrEmpty(src))
                        continue;

                    if (src.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
                    {
                        // Resolve absolute URL if needed
                        string absoluteUrl = new Aspose.Html.Url(src, document.BaseURI).Href;
                        string fileName = $"external_{externalIndex}.svg";

                        // Load external SVG via URL
                        SVGDocument externalSvgDoc = new SVGDocument(absoluteUrl);
                        externalSvgDoc.Save(fileName);

                        csvWriter.WriteLine($"{sourceUrl},external,{fileName}");
                        externalIndex++;
                    }
                }
            }

            Console.WriteLine("SVG extraction and CSV summary completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}