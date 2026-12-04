// Load an HTML file, evaluate "//script[@type='application/ld+json']" XPath, collect script content, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "ldjson.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><script type=\"application/ld+json\">{ \"@context\": \"http://schema.org\" }</script></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to select script elements with type='application/ld+json'
            Aspose.Html.Dom.XPath.IXPathResult xpathResult = document.Evaluate(
                "//script[@type='application/ld+json']",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Collect the script contents
            System.Collections.Generic.List<string> jsonContents = new System.Collections.Generic.List<string>();
            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                Aspose.Html.Dom.Element element = node as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    string text = element.TextContent;
                    jsonContents.Add(text);
                }
            }

            // Save the collected JSON strings to an output file
            System.IO.File.WriteAllLines(outputPath, jsonContents);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}