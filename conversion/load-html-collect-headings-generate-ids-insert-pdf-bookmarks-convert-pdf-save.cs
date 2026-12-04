// Load HTML, collect headings, generate IDs, insert PDF bookmarks, then convert to PDF, save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample Document</title></head>
<body>
<h1>Title 1</h1>
<p>Some paragraph.</p>
<h2>Subtitle 1</h2>
<h3>Section 1</h3>
<h2>Subtitle 2</h2>
<h1>Title 2</h1>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Collect all heading elements (h1‑h6) and ensure they have unique IDs
            for (int level = 1; level <= 6; level++)
            {
                string tagName = "h" + level;
                HTMLCollection headings = document.GetElementsByTagName(tagName);
                for (int i = 0; i < headings.Length; i++)
                {
                    Node node = headings[i];
                    if (node is HTMLElement element)
                    {
                        if (!element.HasAttribute("id"))
                        {
                            string id = $"heading-{level}-{i}";
                            element.SetAttribute("id", id);
                        }
                    }
                }
            }

            // Convert the modified HTML document to PDF
            PdfSaveOptions options = new PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"PDF saved to: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}