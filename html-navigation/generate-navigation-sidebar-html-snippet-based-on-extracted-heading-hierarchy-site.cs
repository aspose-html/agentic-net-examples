// Generate a navigation sidebar HTML snippet based on extracted heading hierarchy for the site.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Net;

namespace NavigationSidebarGenerator
{
    class OutlineNode
    {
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
                string outputFolder = "OutputSidebar";

                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
                {
                    // Load HTML document
                    Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

                    // Select all heading elements
                    Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

                    // Build outline hierarchy
                    List<OutlineNode> root = new List<OutlineNode>();
                    Stack<OutlineNode> stack = new Stack<OutlineNode>();

                    for (int i = 0; i < headings.Length; i++)
                    {
                        Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)headings[i];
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

                    // Generate HTML snippet for navigation sidebar
                    string sidebarHtml = GenerateHtml(root);

                    // Write snippet to output file
                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + "_sidebar.html");
                    File.WriteAllText(outputPath, sidebarHtml);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        static string GenerateHtml(List<OutlineNode> nodes)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<ul>");
            foreach (var node in nodes)
            {
                sb.Append("<li>");
                sb.Append(WebUtility.HtmlEncode(node.Text));
                if (node.Children != null && node.Children.Count > 0)
                {
                    sb.Append(GenerateHtml(node.Children));
                }
                sb.Append("</li>");
            }
            sb.Append("</ul>");
            return sb.ToString();
        }
    }
}