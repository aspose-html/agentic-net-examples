// Load an HTML file, evaluate "//p[normalize-space()]" XPath, collect non-empty paragraph text, and save.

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
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<p>First paragraph.</p>
<p>   </p>
<p>Second paragraph with <b>bold</b> text.</p>
<div>Not a paragraph.</div>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to select <p> elements with non-empty normalized text
            IXPathResult xpathResult = document.Evaluate(
                "//p[normalize-space()]",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Collect non-empty paragraph texts
            List<string> paragraphs = new List<string>();
            Aspose.Html.Dom.Node node = xpathResult.IterateNext();
            while (node != null)
            {
                Aspose.Html.Dom.Element element = node as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    Aspose.Html.HTMLElement htmlElement = element as Aspose.Html.HTMLElement;
                    if (htmlElement != null)
                    {
                        string text = htmlElement.TextContent;
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            paragraphs.Add(text.Trim());
                        }
                    }
                }
                node = xpathResult.IterateNext();
            }

            // Create a new HTML document to store collected paragraphs
            Aspose.Html.HTMLDocument newDoc = new Aspose.Html.HTMLDocument();
            Aspose.Html.HTMLElement body = newDoc.Body;

            foreach (string paraText in paragraphs)
            {
                Aspose.Html.HTMLParagraphElement p = (Aspose.Html.HTMLParagraphElement)newDoc.CreateElement("p");
                Aspose.Html.Dom.Text textNode = newDoc.CreateTextNode(paraText);
                p.AppendChild(textNode);
                body.AppendChild(p);
            }

            // Save the new document
            newDoc.Save(outputPath);

            Console.WriteLine($"Collected {paragraphs.Count} paragraph(s) and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}