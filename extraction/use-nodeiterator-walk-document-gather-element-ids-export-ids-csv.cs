// Use NodeIterator to walk the document, gather element IDs, and export them to ids.csv.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "input";
            string outputFolder = "output";

            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Create a minimal sample HTML file if none exists
            string samplePath = Path.Combine(inputFolder, "sample.html");
            if (!File.Exists(samplePath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <div id=""header"">Header</div>
    <p id=""para1"">Paragraph 1</p>
    <span>No ID</span>
    <section id=""sectionA"">
        <article id=""article1"">Article</article>
    </section>
</body>
</html>";
                File.WriteAllText(samplePath, sampleHtml);
            }

            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                // Load the HTML document
                var document = new Aspose.Html.HTMLDocument(htmlPath);

                // Create a NodeIterator to walk all element nodes
                INodeIterator iterator = document.CreateNodeIterator(
                    document.DocumentElement,
                    NodeFilter.SHOW_ELEMENT,
                    null);

                var ids = new List<string>();
                Node node;
                while ((node = iterator.NextNode()) != null)
                {
                    var element = node as Element;
                    if (element != null)
                    {
                        string id = element.GetAttribute("id");
                        if (!string.IsNullOrEmpty(id))
                            ids.Add(id);
                    }
                }
                iterator.Detach();

                // Export IDs to CSV
                string csvPath = Path.Combine(
                    outputFolder,
                    Path.GetFileNameWithoutExtension(htmlPath) + "_ids.csv");
                File.WriteAllLines(csvPath, ids);
            }

            Console.WriteLine("ID extraction completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}