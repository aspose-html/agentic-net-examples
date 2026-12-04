// Collect heading information with a task-local DOM heading collector and export ids and levels to headings.json.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html.Dom;

namespace HeadingCollector
{
    public class OutlineNode
    {
        public string Id { get; set; }
        public string Text { get; set; }
        public int Level { get; set; }
        public List<OutlineNode> Children { get; set; }
    }

    class Program
    {
        static void Main()
        {
            try
            {
                string inputFolder = "InputHtml";
                string outputFolder = "OutputJson";

                if (!Directory.Exists(inputFolder))
                {
                    Directory.CreateDirectory(inputFolder);
                    // Create a minimal sample HTML file
                    string samplePath = Path.Combine(inputFolder, "sample.html");
                    File.WriteAllText(samplePath,
@"<html>
<head><title>Sample</title></head>
<body>
<h1 id='h1'>Title</h1>
<p>Some paragraph.</p>
<h2 id='h2a'>Section A</h2>
<h3 id='h3a'>Subsection A1</h3>
<h2 id='h2b'>Section B</h2>
</body>
</html>");
                }

                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
                {
                    Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);
                    var headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");
                    var root = new List<OutlineNode>();
                    var stack = new Stack<OutlineNode>();

                    for (int i = 0; i < headings.Length; i++)
                    {
                        Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)headings[i];
                        string tag = element.TagName.ToLower();
                        int level = int.Parse(tag.Substring(1));

                        var node = new OutlineNode
                        {
                            Id = element.Id,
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

                    string json = JsonSerializer.Serialize(root, new JsonSerializerOptions { WriteIndented = true });
                    string jsonPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + ".json");
                    File.WriteAllText(jsonPath, json);
                }

                Console.WriteLine("Heading extraction completed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}