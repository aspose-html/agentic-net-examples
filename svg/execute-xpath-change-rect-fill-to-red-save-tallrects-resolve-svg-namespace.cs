// Execute XPath "//svg:rect[@height>100]" with Evaluate, change each rectangle's fill to red, and save to tallrects.svg, resolving the svg prefix to http://www.w3.org/2000/svg.

using System;
using System.IO;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.svg";
            string outputPath = "tallrects.svg";

            if (!File.Exists(inputPath))
            {
                string sampleSvg = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <rect x=""10"" y=""10"" width=""50"" height=""120"" fill=""blue""/>
  <rect x=""70"" y=""10"" width=""50"" height=""80"" fill=""green""/>
</svg>";
                File.WriteAllText(inputPath, sampleSvg);
            }

            using (SVGDocument document = new SVGDocument(inputPath))
            {
                string xpath = "//svg:rect[@height>100]";
                IXPathNSResolver resolver = new SimpleNsResolver();
                XPathResultType resultType = XPathResultType.UnorderedNodeIterator;

                IXPathResult result = (IXPathResult)document.Evaluate(xpath, document, resolver, resultType, null);

                Node node;
                while ((node = result.IterateNext()) != null)
                {
                    Element element = node as Element;
                    if (element != null)
                    {
                        element.SetAttribute("fill", "red");
                    }
                }

                document.Save(outputPath);
                Console.WriteLine($"Modified SVG saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private class SimpleNsResolver : IXPathNSResolver
    {
        public string LookupNamespaceURI(string prefix)
        {
            if (prefix == "svg")
                return "http://www.w3.org/2000/svg";
            return null;
        }
    }
}