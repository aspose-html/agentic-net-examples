// Load a local HTML document, create a NodeIterator starting at a section, filter for heading nodes, and write each heading text to a list file.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "Input";
            string outputFolder = "Output";

            if (!System.IO.Directory.Exists(inputFolder))
                System.IO.Directory.CreateDirectory(inputFolder);
            if (!System.IO.Directory.Exists(outputFolder))
                System.IO.Directory.CreateDirectory(outputFolder);

            // Create a minimal sample HTML file if none exist
            string[] htmlFiles = System.IO.Directory.GetFiles(inputFolder, "*.html");
            if (htmlFiles.Length == 0)
            {
                string samplePath = System.IO.Path.Combine(inputFolder, "sample.html");
                string sampleContent = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<section>
<h1>First Heading</h1>
<p>Some paragraph.</p>
<h2>Second Heading</h2>
<div>
<h3>Third Heading</h3>
</div>
</section>
</body>
</html>";
                System.IO.File.WriteAllText(samplePath, sampleContent);
                htmlFiles = new string[] { samplePath };
            }

            foreach (string htmlPath in System.IO.Directory.GetFiles(inputFolder, "*.html"))
            {
                // Load the HTML document
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

                // Find the first <section> element to start iteration
                Aspose.Html.HTMLElement section = (Aspose.Html.HTMLElement)document.QuerySelector("section");
                if (section == null)
                    continue; // No section found, skip this file

                // Create a NodeIterator starting at the section
                INodeIterator iterator = document.CreateNodeIterator(section);

                List<string> headings = new List<string>();
                Node node;
                while ((node = iterator.NextNode()) != null)
                {
                    if (node is Aspose.Html.HTMLElement element)
                    {
                        string tag = element.TagName.ToLower();
                        if (tag.Length == 2 && tag[0] == 'h' && char.IsDigit(tag[1]))
                        {
                            string text = element.TextContent.Trim();
                            if (!string.IsNullOrEmpty(text))
                                headings.Add(text);
                        }
                    }
                }

                // Write headings to a list file
                string listPath = System.IO.Path.Combine(outputFolder,
                    System.IO.Path.GetFileNameWithoutExtension(htmlPath) + "_headings.txt");
                System.IO.File.WriteAllLines(listPath, headings);
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}