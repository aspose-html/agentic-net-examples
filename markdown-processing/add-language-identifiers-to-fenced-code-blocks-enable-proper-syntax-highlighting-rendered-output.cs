// Add language identifiers to fenced code blocks to enable proper syntax highlighting in rendered output.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown with a code fence (no language identifier)
            string markdown = "Here is some C# code:\n```\nConsole.WriteLine(\"Hello, World!\");\n```";

            // Convert markdown string to a stream
            byte[] markdownBytes = Encoding.UTF8.GetBytes(markdown);
            using (MemoryStream markdownStream = new MemoryStream(markdownBytes))
            {
                // Convert markdown to HTMLDocument
                HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

                // Add language identifier to all <code> elements
                HTMLCollection codeElements = htmlDoc.GetElementsByTagName("code");
                for (int i = 0; i < codeElements.Length; i++)
                {
                    if (codeElements[i] is HTMLElement codeElement)
                    {
                        codeElement.SetAttribute("class", "language-csharp");
                    }
                }

                // Save the modified HTML to a file
                string outputPath = "output.html";
                htmlDoc.Save(outputPath);
                Console.WriteLine($"HTML saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}