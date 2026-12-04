// Remove duplicate ID attributes by appending numeric suffixes to ensure uniqueness throughout the document.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with duplicate IDs
            string htmlContent = "<html><body>" +
                                 "<div id='item'>First</div>" +
                                 "<p id='item'>Second</p>" +
                                 "<span id='unique'>Third</span>" +
                                 "<div id='item'>Fourth</div>" +
                                 "</body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all elements in the document
            Aspose.Html.Collections.HTMLCollection allElements = document.GetElementsByTagName("*");

            // Track occurrences of each ID
            var idCounts = new Dictionary<string, int>(StringComparer.Ordinal);

            for (int i = 0; i < allElements.Length; i++)
            {
                var element = (Aspose.Html.HTMLElement)allElements[i];
                string id = element.GetAttribute("id");
                if (string.IsNullOrEmpty(id))
                    continue;

                if (!idCounts.ContainsKey(id))
                {
                    idCounts[id] = 1; // first occurrence, keep original ID
                }
                else
                {
                    int count = ++idCounts[id];
                    string newId = id + count; // append numeric suffix
                    element.SetAttribute("id", newId);
                }
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'. Duplicate IDs have been made unique.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}