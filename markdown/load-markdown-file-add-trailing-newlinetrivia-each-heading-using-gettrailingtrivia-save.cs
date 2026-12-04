// Load a markdown file, add trailing NewLineTrivia to each heading using GetTrailingTrivia, then save.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.md";
            string outputPath = "output.html";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleMarkdown = "# Heading 1\nSome text.\n## Heading 2\nMore text.";
                File.WriteAllText(inputPath, sampleMarkdown, Encoding.UTF8);
            }

            // Load markdown content into a memory stream
            byte[] markdownBytes = Encoding.UTF8.GetBytes(File.ReadAllText(inputPath, Encoding.UTF8));
            using (MemoryStream stream = new MemoryStream(markdownBytes))
            {
                // Convert markdown to HTMLDocument
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                // Select all heading elements
                Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

                // Append a newline text node after each heading
                for (int i = 0; i < headings.Length; i++)
                {
                    Aspose.Html.HTMLElement heading = headings[i] as Aspose.Html.HTMLElement;
                    if (heading != null)
                    {
                        Aspose.Html.Dom.Text newline = document.CreateTextNode("\n");
                        Aspose.Html.Dom.Node parent = heading.ParentNode;
                        Aspose.Html.Dom.Node nextSibling = heading.NextSibling;

                        if (nextSibling != null)
                        {
                            parent.InsertBefore(newline, nextSibling);
                        }
                        else
                        {
                            parent.AppendChild(newline);
                        }
                    }
                }

                // Save the modified HTML document
                document.Save(outputPath);

                // Output result information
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