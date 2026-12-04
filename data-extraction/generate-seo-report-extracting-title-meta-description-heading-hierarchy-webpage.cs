// Generate an SEO report by extracting title, meta description, and heading hierarchy from a webpage.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html;
using Aspose.Html.Collections;

public class OutlineNode
{
    public string Text { get; set; }
    public int Level { get; set; }
    public List<OutlineNode> Children { get; set; }
}

public class SeoReport
{
    public string Title { get; set; }
    public string Description { get; set; }
    public List<OutlineNode> Headings { get; set; }
}

public class Program
{
    public static void Main()
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "OutputReport";

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);

            // Create a sample HTML file if none exist
            if (Directory.GetFiles(inputFolder, "*.html").Length == 0)
            {
                string samplePath = Path.Combine(inputFolder, "sample.html");
                File.WriteAllText(samplePath, "<!DOCTYPE html><html><head><title>Sample Page</title><meta name=\"description\" content=\"This is a sample page for SEO report.\"></head><body><h1>Welcome</h1><h2>Overview</h2><h3>Details</h3></body></html>");
            }

            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                HTMLDocument document = new HTMLDocument(htmlPath);

                // Extract title
                string title = document.Title;

                // Extract meta description
                string description = string.Empty;
                HTMLElement metaElement = document.QuerySelector("meta[name='description']") as HTMLElement;
                if (metaElement != null)
                {
                    string attrValue = metaElement.GetAttribute("content");
                    if (!string.IsNullOrEmpty(attrValue))
                        description = attrValue.Trim();
                }

                // Extract heading hierarchy
                Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");
                List<OutlineNode> root = new List<OutlineNode>();
                Stack<OutlineNode> stack = new Stack<OutlineNode>();

                for (int i = 0; i < headings.Length; i++)
                {
                    HTMLElement element = (HTMLElement)headings[i];
                    string tag = element.TagName.ToLower();
                    int level = int.Parse(tag.Substring(1));

                    OutlineNode node = new OutlineNode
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

                SeoReport report = new SeoReport
                {
                    Title = title,
                    Description = description,
                    Headings = root
                };

                string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
                string jsonPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + ".json");
                File.WriteAllText(jsonPath, json);
            }

            Console.WriteLine("SEO reports generated successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}