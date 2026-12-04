// Extract ordered list item text using document.QuerySelectorAll('ol li') and save to ordered_list.txt.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with an ordered list
            string html = "<html><body><ol><li>First item</li><li>Second item</li><li>Third item</li></ol></body></html>";

            // Load HTML into a document (inline content)
            HTMLDocument document = new HTMLDocument(html, "about:blank");

            // Select all <li> elements inside <ol>
            Aspose.Html.Collections.NodeList nodes = document.QuerySelectorAll("ol li");

            // Collect the text of each list item
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < nodes.Length; i++)
            {
                HTMLElement element = (HTMLElement)nodes[i];
                builder.AppendLine(element.InnerHTML);
            }

            // Save the extracted texts to a file
            string outputPath = "ordered_list.txt";
            File.WriteAllText(outputPath, builder.ToString());

            Console.WriteLine("Ordered list items have been saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}