// Build a markdown file with only extracted ATX headings by creating a new tree and saving to headings_only.md.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "input";
            string outputFolder = "output";

            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Create a minimal sample HTML file if none exist
            if (Directory.GetFiles(inputFolder, "*.html").Length == 0)
            {
                string samplePath = Path.Combine(inputFolder, "sample.html");
                string sampleContent = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<h1>Title 1</h1>
<p>Some text.</p>
<h2>Subtitle 1.1</h2>
<h3>Subsubtitle 1.1.1</h3>
<h2>Subtitle 1.2</h2>
<h1>Title 2</h1>
<h4>Deep Heading</h4>
</body>
</html>";
                File.WriteAllText(samplePath, sampleContent);
            }

            List<OutlineNode> allRoots = new List<OutlineNode>();

            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                // Load HTML document
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

                // Select all heading elements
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

                allRoots.AddRange(root);
            }

            // Build markdown content
            StringBuilder markdown = new StringBuilder();
            foreach (var node in allRoots)
                AppendMarkdown(node, markdown);

            string markdownPath = Path.Combine(outputFolder, "headings_only.md");
            File.WriteAllText(markdownPath, markdown.ToString());

            Console.WriteLine($"Headings extracted to: {markdownPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void AppendMarkdown(OutlineNode node, StringBuilder sb)
    {
        sb.AppendLine($"{new string('#', node.Level)} {node.Text}");
        foreach (var child in node.Children)
            AppendMarkdown(child, sb);
    }
}

class OutlineNode
{
    public string Text { get; set; }
    public int Level { get; set; }
    public List<OutlineNode> Children { get; set; }
}