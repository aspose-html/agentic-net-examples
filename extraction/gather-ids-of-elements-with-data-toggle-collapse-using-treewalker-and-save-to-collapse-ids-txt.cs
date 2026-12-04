// Gather ids of elements with data-toggle="collapse" using TreeWalker and save to collapse_ids.txt.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "collapse_ids.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<body>
<div id=""section1"" data-toggle=""collapse"">Content 1</div>
<div id=""section2"" data-toggle=""expand"">Content 2</div>
<div id=""section3"" data-toggle=""collapse"">Content 3</div>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a TreeWalker to traverse all element nodes
            var walker = document.CreateTreeWalker(
                document.DocumentElement,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT,
                null);

            var ids = new List<string>();

            // Walk through the nodes and collect ids of elements with data-toggle="collapse"
            while (walker.NextNode() != null)
            {
                var element = walker.CurrentNode as Aspose.Html.HTMLElement;
                if (element != null &&
                    element.HasAttribute("data-toggle") &&
                    element.GetAttribute("data-toggle") == "collapse")
                {
                    string id = element.GetAttribute("id");
                    if (!string.IsNullOrEmpty(id))
                    {
                        ids.Add(id);
                    }
                }
            }

            // Save the collected ids to a text file
            File.WriteAllLines(outputPath, ids);
            Console.WriteLine($"Collected {ids.Count} id(s) and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}