// Ensure headings from a task-local DOM heading collector have unique ids, assign missing ones, and save updated HTML.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Title</h1><h2 id=\"dup\">Section 1</h2><h2 id=\"dup\">Section 2</h2><h3></h3></body></html>";
            string baseUri = "about:blank";

            // Load the document from the string content
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Select all heading elements (h1–h6)
            var nodeList = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

            var usedIds = new HashSet<string>();
            int generatedCounter = 1;

            for (int i = 0; i < nodeList.Length; i++)
            {
                var element = nodeList[i] as Aspose.Html.HTMLElement;
                if (element == null)
                    continue;

                string id = element.GetAttribute("id");
                if (string.IsNullOrEmpty(id))
                {
                    // Assign a new unique id
                    id = "heading" + generatedCounter++;
                    element.SetAttribute("id", id);
                }
                else
                {
                    // Ensure the existing id is unique
                    if (usedIds.Contains(id))
                    {
                        string newId;
                        int suffix = 1;
                        do
                        {
                            newId = id + "_" + suffix++;
                        } while (usedIds.Contains(newId));
                        element.SetAttribute("id", newId);
                        id = newId;
                    }
                }
                usedIds.Add(id);
            }

            // Save the updated HTML to a file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "updated.html");
            document.Save(outputPath);
            Console.WriteLine("Updated HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}