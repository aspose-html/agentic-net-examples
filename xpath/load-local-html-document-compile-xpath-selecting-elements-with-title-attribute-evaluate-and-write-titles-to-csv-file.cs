// Load a local HTML document, compile an XPath selecting elements with title attribute, evaluate it, and write the titles to a CSV file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = "titles.csv";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body>" +
                                    "<div title=\"First Title\"><p>Content</p></div>" +
                                    "<span title=\"Second Title\"></span>" +
                                    "<a href=\"#\" title=\"Third Title\">Link</a>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Compile and evaluate XPath to select elements with a title attribute
            IXPathResult xpathResult = document.Evaluate(
                "//*[@title]",
                document,
                null,
                XPathResultType.UnorderedNodeIterator,
                null);

            // Write the extracted titles to a CSV file
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                // Optional header
                writer.WriteLine("Title");

                Node node;
                while ((node = xpathResult.IterateNext()) != null)
                {
                    Element element = (Element)node;
                    string title = element.GetAttribute("title");
                    // Escape double quotes by doubling them
                    string escapedTitle = title?.Replace("\"", "\"\"");
                    writer.WriteLine($"\"{escapedTitle}\"");
                }
            }

            Console.WriteLine($"Titles have been extracted to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}