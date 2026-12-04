// For a supplied Markdown document, append multiple headings of levels 1, 2, and 3 sequentially to a tree and save.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown file and output JSON file
            string inputPath = "sample.md";
            string outputPath = "outline.json";

            // Ensure sample markdown exists
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
@"# Title 1
## Subtitle 1.1
### Subsubtitle 1.1.1
## Subtitle 1.2
# Title 2
### Subsubtitle 2.1.1
## Subtitle 2.2
# Title 3");
            }

            // Convert markdown to HTMLDocument
            HTMLDocument doc = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Select all heading elements (h1, h2, h3)
            Aspose.Html.Collections.NodeList headings = doc.QuerySelectorAll("h1, h2, h3");

            // Build outline tree
            var root = new List<OutlineNode>();
            var stack = new Stack<OutlineNode>();

            for (int i = 0; i < headings.Length; i++)
            {
                HTMLElement element = (HTMLElement)headings[i];
                string tag = element.TagName.ToLower();
                int level = int.Parse(tag.Substring(1));

                var node = new OutlineNode
                {
                    Text = element.TextContent.Trim(),
                    Level = level,
                    Children = new List<OutlineNode>()
                };

                while (stack.Count > 0 && stack.Peek().Level >= level)
                    stack.Pop();

                if (stack.Count == 0)
                    root.Add(node);
                else
                    stack.Peek().Children.Add(node);

                stack.Push(node);
            }

            // Serialize tree to JSON
            string json = JsonSerializer.Serialize(root, new JsonSerializerOptions { WriteIndented = true });

            // Save JSON to file
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Outline saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

class OutlineNode
{
    public string Text { get; set; }
    public int Level { get; set; }
    public List<OutlineNode> Children { get; set; }
}