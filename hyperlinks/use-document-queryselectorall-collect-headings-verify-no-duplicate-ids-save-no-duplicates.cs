// Use document.QuerySelectorAll to collect headings, verify no duplicate IDs, and save as no_duplicates.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "no_duplicates.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                                    "<h1 id=\"h1\">Heading 1</h1>" +
                                    "<h2 id=\"h2\">Heading 2</h2>" +
                                    "<h3 id=\"h1\">Duplicate ID</h3>" +
                                    "</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all heading elements
            var headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

            // Verify that IDs are unique
            var seenIds = new System.Collections.Generic.HashSet<string>();
            for (int i = 0; i < headings.Length; i++)
            {
                var element = (Aspose.Html.Dom.Element)headings[i];
                string id = element.GetAttribute("id");
                if (!string.IsNullOrEmpty(id))
                {
                    if (!seenIds.Add(id))
                    {
                        Console.WriteLine($"Duplicate ID found: {id}");
                    }
                }
            }

            // Save the document
            document.Save(outputPath);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}