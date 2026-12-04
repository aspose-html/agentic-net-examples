// Execute XPath "//svg:*[@id='target']" with Evaluate, modify visibility attribute, and save to targetvisibility.svg, resolving the svg prefix to http://www.w3.org/2000/svg.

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
            string outputPath = "targetvisibility.svg";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200""><rect id=""target"" width=""100"" height=""100"" fill=""red""/></svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Load the SVG document
            SVGDocument document = new SVGDocument(inputPath, "about:blank");

            // Namespace resolver for the 'svg' prefix
            IXPathNSResolver resolver = new SimpleNsResolver();

            // Evaluate XPath to select nodes with id='target'
            string xpath = "//svg:*[@id='target']";
            IXPathResult result = document.Evaluate(
                xpath,
                document.DocumentElement,
                resolver,
                XPathResultType.UnorderedNodeIterator,
                null);

            // Modify the 'visibility' attribute of each matched node
            Node node;
            while ((node = result.IterateNext()) != null)
            {
                if (node is Element element)
                {
                    element.SetAttribute("visibility", "hidden");
                }
            }

            // Save the modified SVG
            document.Save(outputPath);

            Console.WriteLine("Modified SVG saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    // Simple namespace resolver for XPath evaluation
    private class SimpleNsResolver : Aspose.Html.Dom.XPath.IXPathNSResolver
    {
        public string LookupNamespaceURI(string prefix)
        {
            if (prefix == "svg")
                return "http://www.w3.org/2000/svg";
            return null;
        }
    }
}