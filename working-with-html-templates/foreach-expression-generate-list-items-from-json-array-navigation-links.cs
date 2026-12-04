// Use a foreach expression to generate list items from a JSON array of navigation links.

using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample JSON array of navigation links
            string json = "[{\"href\":\"https://example.com\",\"text\":\"Home\"},{\"href\":\"https://example.com/about\",\"text\":\"About\"},{\"href\":\"https://example.com/contact\",\"text\":\"Contact\"}]";

            // Parse JSON
            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                JsonElement root = doc.RootElement;
                if (root.ValueKind != JsonValueKind.Array)
                {
                    Console.WriteLine("JSON is not an array.");
                    return;
                }

                // Create an HTML document with minimal markup
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("<html><body></body></html>", "about:blank"))
                {
                    // Create a <ul> element and append to body
                    Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)document.CreateElement("ul");
                    document.Body.AppendChild(ul);

                    // Iterate over JSON array and generate list items
                    foreach (JsonElement linkElement in root.EnumerateArray())
                    {
                        string href = linkElement.GetProperty("href").GetString() ?? string.Empty;
                        string text = linkElement.GetProperty("text").GetString() ?? string.Empty;

                        // Create <li><a href="...">text</a></li>
                        Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)document.CreateElement("li");
                        Aspose.Html.HTMLElement a = (Aspose.Html.HTMLElement)document.CreateElement("a");
                        a.SetAttribute("href", href);
                        a.TextContent = text;
                        li.AppendChild(a);
                        ul.AppendChild(li);
                    }

                    // Save the resulting HTML to a file
                    string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "navigation.html");
                    document.Save(outputPath);
                    Console.WriteLine($"HTML file saved to: {outputPath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}