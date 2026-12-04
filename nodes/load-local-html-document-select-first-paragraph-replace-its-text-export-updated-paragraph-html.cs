// Load a local HTML document, select the first paragraph with QuerySelector('p'), replace its text using CreateTextNode and ReplaceChild, and export the updated paragraph HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = "updated_paragraph.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Original paragraph text.</p></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the local HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select the first <p> element
            var paragraph = (Aspose.Html.HTMLElement)document.QuerySelector("p");
            if (paragraph == null)
                throw new InvalidOperationException("Paragraph element not found.");

            // Create a new text node with replacement text
            var newTextNode = document.CreateTextNode("This is the replaced paragraph text.");

            // Replace the existing text node with the new one
            var oldTextNode = paragraph.FirstChild;
            if (oldTextNode != null)
                paragraph.ReplaceChild(newTextNode, oldTextNode);
            else
                paragraph.AppendChild(newTextNode);

            // Export the updated paragraph HTML
            string updatedParagraphHtml = paragraph.OuterHTML;
            File.WriteAllText(outputPath, updatedParagraphHtml);

            Console.WriteLine($"Updated paragraph saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}