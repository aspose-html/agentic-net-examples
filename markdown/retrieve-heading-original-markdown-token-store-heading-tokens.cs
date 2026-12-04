// Retrieve each heading"s original markdown token with GetOpeningTag and store tokens in heading_tokens.txt.

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content
            string markdown = "# Heading 1\n## Heading 2\n### Heading 3\nRegular text.\n#### Heading 4";

            // Convert markdown to HTMLDocument
            using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
            {
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                // Select all heading elements
                Aspose.Html.Collections.NodeList headingNodes = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

                List<string> tokens = new List<string>();

                for (int i = 0; i < headingNodes.Length; i++)
                {
                    // Cast to Element to access TagName
                    Aspose.Html.Dom.Element element = (Aspose.Html.Dom.Element)headingNodes[i];
                    string token = $"<{element.TagName.ToLower()}>";
                    tokens.Add(token);
                }

                // Write tokens to file
                string outputPath = "heading_tokens.txt";
                File.WriteAllLines(outputPath, tokens);
                Console.WriteLine($"Retrieved {tokens.Count} heading tokens. Saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}