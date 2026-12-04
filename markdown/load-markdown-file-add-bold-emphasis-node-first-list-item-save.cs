// Load a markdown file, add a new Emphasis node for bold inside the first list item and save.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths
            string markdownPath = "sample.md";
            string outputPath = "output.html";

            // Ensure a sample markdown file exists
            if (!File.Exists(markdownPath))
            {
                string sampleMarkdown = "- Item 1\n- Item 2\n";
                File.WriteAllText(markdownPath, sampleMarkdown, Encoding.UTF8);
            }

            // Load markdown content into a stream
            byte[] markdownBytes = Encoding.UTF8.GetBytes(File.ReadAllText(markdownPath, Encoding.UTF8));
            using (MemoryStream markdownStream = new MemoryStream(markdownBytes))
            {
                // Convert markdown to HTMLDocument
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

                // Find the first <li> element
                Aspose.Html.Collections.HTMLCollection liCollection = document.GetElementsByTagName("li");
                if (liCollection.Length == 0)
                {
                    Console.WriteLine("No list items found in the document.");
                }
                else
                {
                    Aspose.Html.HTMLElement firstLi = liCollection[0] as Aspose.Html.HTMLElement;
                    if (firstLi != null)
                    {
                        // Create a <strong> element for bold emphasis
                        Aspose.Html.HTMLElement strong = document.CreateElement("strong") as Aspose.Html.HTMLElement;
                        strong.TextContent = "Bold";

                        // Append the <strong> element inside the first list item
                        firstLi.AppendChild(strong);
                    }
                }

                // Save the modified document as HTML
                document.Save(outputPath);
                Console.WriteLine("Modified document saved to: " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}