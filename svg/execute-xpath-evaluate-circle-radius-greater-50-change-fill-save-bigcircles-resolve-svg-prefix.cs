// Execute XPath "//svg:circle[@r>50]" with Evaluate, change each circle's fill color, and save to bigcircles.svg, resolving the svg prefix to http://www.w3.org/2000/svg.

using System;
using System.IO;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input SVG file
            string sourcePath = "sample.svg";
            if (!File.Exists(sourcePath))
            {
                string sampleSvg = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
    <circle cx=""100"" cy=""100"" r=""30"" fill=""blue"" />
    <circle cx=""100"" cy=""100"" r=""60"" fill=""green"" />
    <circle cx=""100"" cy=""100"" r=""80"" fill=""yellow"" />
</svg>";
                File.WriteAllText(sourcePath, sampleSvg);
            }

            // Load SVG document
            using (SVGDocument document = new SVGDocument(sourcePath))
            {
                // Evaluate XPath to find circles with radius > 50
                IXPathResult result = document.Evaluate(
                    "//svg:circle[@r>50]",
                    document,
                    new SvgNamespaceResolver(),
                    XPathResultType.UnorderedNodeIterator,
                    null);

                // Iterate over matched nodes and change fill color
                Node node;
                while ((node = result.IterateNext()) != null)
                {
                    // Cast to Element to modify attributes
                    Element element = node as Element;
                    if (element != null)
                    {
                        element.SetAttribute("fill", "red");
                    }
                }

                // Save modified SVG
                string outputPath = "bigcircles.svg";
                document.Save(outputPath);
                Console.WriteLine($"Modified SVG saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    // Namespace resolver for SVG prefix
    private class SvgNamespaceResolver : IXPathNSResolver
    {
        public string LookupNamespaceURI(string prefix)
        {
            if (prefix == "svg")
                return "http://www.w3.org/2000/svg";
            return null;
        }
    }
}