// Extract text from selectors "article h2, article p" using document.QuerySelectorAll('article h2, article p') and save to article_sections.txt.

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
            // Sample HTML content with article elements
            string htmlContent = "<html><body>" +
                                 "<article><h2>Title 1</h2><p>Paragraph 1.</p></article>" +
                                 "<article><h2>Title 2</h2><p>Paragraph 2.</p></article>" +
                                 "</body></html>";

            // Load HTML document from string
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Select all h2 and p elements inside article tags
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("article h2, article p");

            // Collect inner HTML of each selected element
            StringBuilder sb = new StringBuilder();
            foreach (HTMLElement element in elements)
            {
                sb.AppendLine(element.InnerHTML);
            }

            // Save extracted text to file
            string outputPath = "article_sections.txt";
            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine("Extraction completed. Output saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}