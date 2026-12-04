// Extract ids of sections with id attributes via XPath and write them to sections_ids.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputFolder = "Input";
            string outputFolder = "Output";
            string htmlFileName = "sample.html";
            string outputFileName = "sections_ids.txt";

            // Ensure folders exist
            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Prepare sample HTML file (if it does not exist)
            string htmlPath = Path.Combine(inputFolder, htmlFileName);
            if (!File.Exists(htmlPath))
            {
                string htmlContent = "<html><body>" +
                                     "<section id=\"sec1\"><h1>Title 1</h1></section>" +
                                     "<section><p>No id here</p></section>" +
                                     "<section id=\"sec2\"><h2>Title 2</h2></section>" +
                                     "</body></html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Load the HTML document
            HTMLDocument doc = new HTMLDocument(htmlPath);

            // Evaluate XPath to select all <section> elements with an id attribute
            IXPathResult xpathResult = doc.Evaluate(
                "//section[@id]",
                doc,
                doc.CreateNSResolver(doc),
                XPathResultType.Any,
                null);

            // Collect ids
            List<string> ids = new List<string>();
            Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                // Cast to HTMLElement to access attributes
                HTMLElement element = (HTMLElement)node;
                string idValue = element.GetAttribute("id");
                if (!string.IsNullOrEmpty(idValue))
                {
                    ids.Add(idValue);
                }
            }

            // Write ids to output file
            string outputPath = Path.Combine(outputFolder, outputFileName);
            File.WriteAllLines(outputPath, ids);

            Console.WriteLine($"Extracted {ids.Count} section id(s) to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}