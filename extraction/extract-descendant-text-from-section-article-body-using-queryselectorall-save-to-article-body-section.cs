// Extract all descendant text from "section.article-body *" using document.QuerySelectorAll('section.article-body *') and save to article_body_section.txt.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = @"
                <html>
                    <body>
                        <section class='article-body'>
                            <p>First paragraph.</p>
                            <div>
                                <span>Nested span text.</span>
                            </div>
                            <ul>
                                <li>List item 1</li>
                                <li>List item 2</li>
                            </ul>
                        </section>
                    </body>
                </html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all descendant elements of the article body
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("section.article-body *");

            // Extract text from each element
            var sb = new StringBuilder();
            foreach (Node node in elements)
            {
                if (node is Aspose.Html.HTMLElement element)
                {
                    sb.AppendLine(element.TextContent);
                }
            }

            // Save extracted text to file
            string outputPath = "article_body_section.txt";
            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine($"Extracted text saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}