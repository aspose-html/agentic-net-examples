// Load HTML, collect headings, ensure each ID is unique, and save.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = @"
                <html>
                <head><title>Sample</title></head>
                <body>
                    <h1 id='title'>First Heading</h1>
                    <h2>Second Heading</h2>
                    <h3 id='title'>Duplicate ID Heading</h3>
                    <h4></h4>
                </body>
                </html>";

            // Load HTML from string (base URI is required)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Collect all heading elements (h1-h6)
            Aspose.Html.Collections.NodeList headingNodes = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

            var existingIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int generatedCounter = 1;

            for (int i = 0; i < headingNodes.Length; i++)
            {
                var heading = (Aspose.Html.HTMLHeadingElement)headingNodes[i];
                string id = heading.GetAttribute("id");

                // If ID is missing or already used, generate a unique one
                if (string.IsNullOrEmpty(id) || !existingIds.Add(id))
                {
                    string newId;
                    do
                    {
                        newId = $"heading-{generatedCounter++}";
                    } while (!existingIds.Add(newId));

                    heading.SetAttribute("id", newId);
                }
                // If ID is unique, it has already been added to the set by Add above
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}