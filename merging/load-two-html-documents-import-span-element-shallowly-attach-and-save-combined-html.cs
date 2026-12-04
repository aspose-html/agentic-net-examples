// Load two HTML documents, import a span element shallowly with ImportNode(node, false), attach it, and save the combined HTML.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML contents
            string htmlContent1 = "<html><head><title>Doc1</title></head><body><p>First document</p></body></html>";
            string htmlContent2 = "<html><head><title>Doc2</title></head><body><p>Second document with <span id='imported'>Import me</span></p></body></html>";

            // Load the two HTML documents from inline content
            using (Aspose.Html.HTMLDocument sourceDocument1 = new Aspose.Html.HTMLDocument(htmlContent1, "about:blank"))
            using (Aspose.Html.HTMLDocument sourceDocument2 = new Aspose.Html.HTMLDocument(htmlContent2, "about:blank"))
            {
                // Create a new empty document to hold the combined result
                using (Aspose.Html.HTMLDocument combinedDocument = new Aspose.Html.HTMLDocument("<html><head></head><body></body></html>", "about:blank"))
                {
                    // Locate the first <span> element in the second source document
                    Aspose.Html.Collections.NodeList spanNodes = sourceDocument2.QuerySelectorAll("span");
                    if (spanNodes.Length > 0)
                    {
                        Aspose.Html.Dom.Node spanNode = spanNodes[0];

                        // Import the span node shallowly (deep = false)
                        Aspose.Html.Dom.Node importedSpan = combinedDocument.ImportNode(spanNode, false);

                        // Append the imported span to the body of the combined document
                        Aspose.Html.Collections.HTMLCollection bodyCollection = combinedDocument.GetElementsByTagName("body");
                        if (bodyCollection.Length > 0)
                        {
                            Aspose.Html.HTMLElement bodyElement = (Aspose.Html.HTMLElement)bodyCollection[0];
                            bodyElement.AppendChild(importedSpan);
                        }
                    }

                    // Save the combined HTML to a file
                    string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "combined.html");
                    combinedDocument.Save(outputPath);
                    Console.WriteLine("Combined HTML saved to: " + outputPath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}