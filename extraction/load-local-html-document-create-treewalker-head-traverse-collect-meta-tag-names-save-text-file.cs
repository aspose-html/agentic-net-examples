// Load a local HTML document, create a TreeWalker for the head, traverse and collect all meta tag names, and save them to a text file.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "meta_names.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <meta name=""description"" content=""Sample description"">
    <meta name=""keywords"" content=""sample,html"">
    <meta charset=""UTF-8"">
    <title>Sample</title>
</head>
<body>
    <p>Hello World!</p>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the local file
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Get the <head> element
                Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
                if (headCollection.Length == 0)
                {
                    Console.WriteLine("No <head> element found.");
                    return;
                }
                Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)headCollection[0];

                // Create a TreeWalker starting at the head element
                Aspose.Html.Dom.Traversal.ITreeWalker walker = document.CreateTreeWalker(head);
                walker.CurrentNode = head;

                // Collect meta tag names
                List<string> metaNames = new List<string>();
                while (walker.NextNode() != null)
                {
                    Aspose.Html.Dom.Node current = walker.CurrentNode;
                    if (current is Aspose.Html.Dom.Element element &&
                        element.TagName.Equals("META", StringComparison.OrdinalIgnoreCase))
                    {
                        string nameAttr = element.GetAttribute("name");
                        if (!string.IsNullOrEmpty(nameAttr))
                        {
                            metaNames.Add(nameAttr);
                        }
                    }
                }

                // Save the collected meta names to a text file
                File.WriteAllLines(outputPath, metaNames);
                Console.WriteLine($"Collected {metaNames.Count} meta name(s) and saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}