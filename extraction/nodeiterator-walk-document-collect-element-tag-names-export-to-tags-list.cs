// Use NodeIterator to walk the document, collect element tag names, and export them to tags_list.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><head><title>Sample</title></head><body><div><p>Hello</p><a href=\"#\">Link</a></div></body></html>";
            // Load document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a NodeIterator to walk all element nodes
            INodeIterator iterator = document.CreateNodeIterator(
                document.Body,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT);

            List<string> tags = new List<string>();
            Node node;
            while ((node = iterator.NextNode()) != null)
            {
                Aspose.Html.HTMLElement element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    tags.Add(element.TagName.ToLower());
                }
            }
            iterator.Detach();

            // Prepare output folder
            string outputFolder = "output";
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Write tags to file
            string outputPath = Path.Combine(outputFolder, "tags_list.txt");
            File.WriteAllLines(outputPath, tags);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}