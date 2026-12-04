// Extract all hyperlink href attributes from anchor tags and write them to a CSV file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body>" +
                                 "<a href=\"https://example.com\">Example</a>" +
                                 "<a href=\"https://test.com\">Test</a>" +
                                 "<a href=\"\">EmptyHref</a>" +
                                 "</body></html>";

            // Load HTML from string (inline content)
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Get all anchor elements
                Aspose.Html.Collections.HTMLCollection anchorCollection = document.GetElementsByTagName("a");

                // Output CSV file path
                string csvPath = "links.csv";

                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(csvPath, false))
                {
                    // Write CSV header
                    writer.WriteLine("Href");

                    // Iterate over anchors and write href values
                    for (int i = 0; i < anchorCollection.Length; i++)
                    {
                        Aspose.Html.Dom.Element anchor = anchorCollection[i];
                        string href = anchor.GetAttribute("href");
                        if (!string.IsNullOrEmpty(href))
                        {
                            writer.WriteLine(href);
                        }
                    }
                }

                Console.WriteLine($"Extracted {anchorCollection.Length} anchor(s) to \"{csvPath}\".");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}