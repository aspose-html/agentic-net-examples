// Load a markdown file, ensure each heading has trailing NewLineTrivia to avoid merging with following content, then save.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input markdown file and output HTML file paths
            string inputPath = "sample.md";
            string outputPath = "output.html";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleContent = "# Sample Title\nThis is a paragraph.\n## Subheading\nMore text.";
                File.WriteAllText(inputPath, sampleContent, Encoding.UTF8);
            }

            // Read markdown content
            string markdown = File.ReadAllText(inputPath, Encoding.UTF8);
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
            {
                // Convert markdown to HTMLDocument
                HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                // Ensure each heading has a trailing newline text node
                Aspose.Html.Collections.NodeList headingNodes = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");
                foreach (Node node in headingNodes)
                {
                    HTMLElement heading = node as HTMLElement;
                    if (heading == null) continue;

                    Node nextSibling = heading.NextSibling;
                    bool needNewline = true;

                    if (nextSibling is Text textNode && textNode.Data == "\n")
                    {
                        needNewline = false;
                    }

                    if (needNewline)
                    {
                        Text newline = document.CreateTextNode("\n");
                        if (nextSibling != null)
                        {
                            heading.ParentNode.InsertBefore(newline, nextSibling);
                        }
                        else
                        {
                            heading.ParentNode.AppendChild(newline);
                        }
                    }
                }

                // Save the modified HTML document
                document.Save(outputPath);
                Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}