// Extract text from ".sidebar li" elements using document.QuerySelectorAll('.sidebar li') and save to sidebar_items.txt.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a sidebar list
            string htmlContent = "<html><body>" +
                                 "<div class='sidebar'><ul>" +
                                 "<li>First item</li>" +
                                 "<li>Second item</li>" +
                                 "<li>Third item</li>" +
                                 "</ul></div>" +
                                 "</body></html>";

            // Load the HTML document from the string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all <li> elements inside elements with class 'sidebar'
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".sidebar li");

            // Collect the inner HTML of each selected element
            var lines = new List<string>();
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                lines.Add(element.InnerHTML);
            }

            // Save the extracted texts to a file
            string outputPath = "sidebar_items.txt";
            File.WriteAllLines(outputPath, lines);

            Console.WriteLine($"Extracted {lines.Count} items and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}