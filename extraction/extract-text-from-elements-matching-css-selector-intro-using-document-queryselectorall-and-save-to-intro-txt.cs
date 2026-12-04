// Extract text from elements matching CSS selector "#intro" using document.QuerySelectorAll('#intro') and save to intro.txt.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with elements having id="intro"
            string htmlContent = "<html><body>" +
                                 "<div id='intro'>Hello World</div>" +
                                 "<p id='intro'>Another intro paragraph</p>" +
                                 "</body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all elements matching the CSS selector "#intro"
            var nodeList = document.QuerySelectorAll("#intro");

            var builder = new StringBuilder();

            for (int i = 0; i < nodeList.Length; i++)
            {
                var node = nodeList[i];
                // Append the text content of each matched element
                builder.AppendLine(node.TextContent);
            }

            // Save extracted text to a file
            File.WriteAllText("intro.txt", builder.ToString());

            Console.WriteLine("Extracted text saved to intro.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}