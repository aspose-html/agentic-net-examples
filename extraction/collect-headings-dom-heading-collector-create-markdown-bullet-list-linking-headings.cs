// Collect headings with a task-local DOM heading collector and create a Markdown bullet list linking to each heading, saving as headings.md.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with headings
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                                 "<h1>Welcome to Aspose</h1>" +
                                 "<h2>Getting Started</h2>" +
                                 "<h3>Installation</h3>" +
                                 "<h2>Features</h2>" +
                                 "<h4>Conversion</h4>" +
                                 "</body></html>";

            // Load HTML document from string
            HTMLDocument doc = new HTMLDocument(htmlContent, "about:blank");

            // Select all heading elements (h1‑h6)
            Aspose.Html.Collections.NodeList headings = doc.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

            StringBuilder markdownBuilder = new StringBuilder();

            foreach (Node node in headings)
            {
                HTMLElement element = node as HTMLElement;
                if (element == null)
                    continue;

                string headingText = element.TextContent ?? string.Empty;
                if (string.IsNullOrWhiteSpace(headingText))
                    continue;

                // Ensure the heading has an id attribute
                string id = element.GetAttribute("id");
                if (string.IsNullOrEmpty(id))
                {
                    id = GenerateId(headingText);
                    element.SetAttribute("id", id);
                }

                // Append markdown bullet linking to the heading
                markdownBuilder.AppendLine("- [" + headingText + "](#" + id + ")");
            }

            // Save the markdown list to a file
            string outputPath = "headings.md";
            File.WriteAllText(outputPath, markdownBuilder.ToString());

            Console.WriteLine("Markdown heading list saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    // Simple id generator: lower‑case, alphanumerics and hyphens only
    private static string GenerateId(string text)
    {
        StringBuilder sb = new StringBuilder();
        foreach (char c in text.ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(c))
                sb.Append(c);
            else if (char.IsWhiteSpace(c) || c == '-')
                sb.Append('-');
        }

        string result = sb.ToString();

        // Collapse multiple hyphens
        while (result.Contains("--"))
            result = result.Replace("--", "-");

        return result.Trim('-');
    }
}