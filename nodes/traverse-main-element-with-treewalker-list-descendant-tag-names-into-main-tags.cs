// Traverse from <main> element with TreeWalker and list each descendant tag name into main_tags.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Dom.Traversal.Filters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><main><section><div><p>Text</p></div></section><article><h1>Header</h1></article></main></body></html>";

            // Load HTML document from string
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Find the <main> element
                Aspose.Html.HTMLElement mainElement = (Aspose.Html.HTMLElement)document.QuerySelector("main");
                if (mainElement == null)
                {
                    Console.WriteLine("No <main> element found.");
                    return;
                }

                // Create a NodeIterator to walk all descendant elements of <main>
                INodeIterator iterator = document.CreateNodeIterator(
                    mainElement,
                    Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT);

                List<string> tagNames = new List<string>();
                Node node;
                while ((node = iterator.NextNode()) != null)
                {
                    Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)node;
                    tagNames.Add(element.TagName.ToLower());
                }

                // Write tag names to file
                string outputPath = "main_tags.txt";
                File.WriteAllLines(outputPath, tagNames);
                Console.WriteLine($"Tag names written to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}