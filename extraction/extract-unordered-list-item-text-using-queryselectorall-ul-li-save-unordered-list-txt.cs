// Extract unordered list item text using document.QuerySelectorAll('ul li') and save to unordered_list.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with an unordered list
            string htmlContent = "<html><body><ul><li>Item 1</li><li>Item 2</li><li>Item 3</li></ul></body></html>";

            // Load the HTML content into a document
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Select all <li> elements inside <ul>
            Aspose.Html.Collections.NodeList nodes = document.QuerySelectorAll("ul li");

            // Collect the text of each list item
            List<string> items = new List<string>();
            for (int i = 0; i < nodes.Length; i++)
            {
                HTMLElement li = (HTMLElement)nodes[i];
                items.Add(li.InnerHTML);
            }

            // Save the extracted items to a text file
            string outputPath = "unordered_list.txt";
            File.WriteAllLines(outputPath, items);

            Console.WriteLine("List items extracted and saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}