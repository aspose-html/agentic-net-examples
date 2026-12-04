// Collect heading IDs with a task-local DOM heading collector and generate a CSV mapping each ID to its text, saving as headings.csv.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><body>" +
                                 "<h1 id=\"title\">Welcome</h1>" +
                                 "<h2>NoId</h2>" +
                                 "<h3 id=\"section1\">Section 1</h3>" +
                                 "<h4 id=\"subsection\">Subsection</h4>" +
                                 "</body></html>";

            // Load HTML document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all heading elements that have an id attribute
            Aspose.Html.Collections.NodeList headingNodes = document.QuerySelectorAll("h1[id], h2[id], h3[id], h4[id], h5[id], h6[id]");

            // Prepare CSV output
            string csvPath = "headings.csv";
            using (StreamWriter csvWriter = new StreamWriter(csvPath, false, Encoding.UTF8))
            {
                csvWriter.WriteLine("Id,Text");
                for (int i = 0; i < headingNodes.Length; i++)
                {
                    Aspose.Html.HTMLElement heading = (Aspose.Html.HTMLElement)headingNodes[i];
                    string id = heading.GetAttribute("id");
                    string text = heading.TextContent.Trim().Replace("\"", "\"\"");
                    csvWriter.WriteLine($"\"{id}\",\"{text}\"");
                }
            }

            Console.WriteLine($"Heading IDs and texts have been saved to '{csvPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}