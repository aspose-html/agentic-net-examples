// Collect heading data with a task-local DOM heading collector and generate JSON mapping id to level and text, saving as headings_info.json.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;

public class HeadingInfo
{
    public int Level { get; set; }
    public string Text { get; set; }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Sample HTML content with headings
            string htmlContent = @"<!DOCTYPE html>
<html>
<body>
    <h1 id=""title"">Welcome to Aspose</h1>
    <h2 id=""subtitle"">Getting Started</h2>
    <h3 id=""section1"">Installation</h3>
    <h4 id=""section2"">Usage</h4>
    <h5 id=""section3"">Advanced Topics</h5>
    <h6 id=""section4"">Conclusion</h6>
</body>
</html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all heading elements
            var headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

            var map = new Dictionary<string, HeadingInfo>();

            foreach (var node in headings)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element == null)
                    continue;

                string id = element.GetAttribute("id");
                if (string.IsNullOrEmpty(id))
                    continue; // Skip headings without id

                string tag = element.TagName.ToLower();
                int level = int.Parse(tag.Substring(1)); // "h2" -> 2

                string text = element.TextContent.Trim();

                map[id] = new HeadingInfo
                {
                    Level = level,
                    Text = text
                };
            }

            // Serialize to JSON
            string json = JsonSerializer.Serialize(map, new JsonSerializerOptions { WriteIndented = true });

            // Save JSON to file
            string outputPath = "headings_info.json";
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Heading information saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}