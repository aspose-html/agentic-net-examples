// Load a markdown file, replace a heading's content with Text and Emphasis nodes after clearing children, then save.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample markdown file
            string markdownPath = "sample.md";
            if (!File.Exists(markdownPath))
            {
                string sampleContent = "# Sample Heading\nParagraph text.";
                File.WriteAllText(markdownPath, sampleContent, Encoding.UTF8);
            }

            // Load markdown into a stream
            byte[] markdownBytes = File.ReadAllBytes(markdownPath);
            using (MemoryStream markdownStream = new MemoryStream(markdownBytes))
            {
                // Convert markdown to HTMLDocument
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

                // Find the first heading element (h1)
                Aspose.Html.HTMLHeadingElement heading = document.QuerySelector("h1") as Aspose.Html.HTMLHeadingElement;
                if (heading != null)
                {
                    // Clear existing children
                    while (heading.FirstChild != null)
                    {
                        heading.RemoveChild(heading.FirstChild);
                    }

                    // Create new text node
                    Aspose.Html.Dom.Text textNode = document.CreateTextNode("Hello ");

                    // Create <em> element with its own text node
                    Aspose.Html.HTMLElement emElement = (Aspose.Html.HTMLElement)document.CreateElement("em");
                    Aspose.Html.Dom.Text emTextNode = document.CreateTextNode("World");
                    emElement.AppendChild(emTextNode);

                    // Append new nodes to the heading
                    heading.AppendChild(textNode);
                    heading.AppendChild(emElement);
                }

                // Save the modified document as HTML
                string outputPath = "output.html";
                document.Save(outputPath);

                Console.WriteLine(document.DocumentElement.OuterHTML);
                Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}