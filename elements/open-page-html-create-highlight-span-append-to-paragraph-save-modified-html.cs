// Open page.html, create a span with class 'highlight', append inside a paragraph, and save modified.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            const string inputPath = "page.html";
            const string outputPath = "modified.html";

            // Ensure the input file exists; create a minimal sample if needed.
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Original paragraph.</p></body></html>");
            }

            // Load the HTML document.
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first paragraph element.
            var paragraphs = document.GetElementsByTagName("p");
            if (paragraphs.Length == 0)
            {
                throw new InvalidOperationException("No <p> elements found in the document.");
            }
            var paragraph = (Aspose.Html.HTMLElement)paragraphs[0];

            // Create a <span> element with class 'highlight'.
            var span = (Aspose.Html.HTMLElement)document.CreateElement("span");
            span.SetAttribute("class", "highlight");
            span.AppendChild(document.CreateTextNode("Highlighted text"));

            // Append the span inside the paragraph.
            paragraph.AppendChild(span);

            // Save the modified document.
            document.Save(outputPath);

            Console.WriteLine($"Document modified and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}