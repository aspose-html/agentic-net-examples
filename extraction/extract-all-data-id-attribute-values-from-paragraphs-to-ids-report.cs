// Extract all data-id attribute values from paragraphs and write them to ids_report.csv.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with paragraphs containing data-id attributes
            string htmlContent = "<html><body>" +
                                 "<p data-id=\"123\">First paragraph</p>" +
                                 "<p>No data-id here</p>" +
                                 "<p data-id=\"456\">Second paragraph</p>" +
                                 "<p data-id=\"789\">Third paragraph</p>" +
                                 "</body></html>";

            // Load the HTML document from the string (use two‑argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all paragraph elements
            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");

            // Prepare CSV file
            using (StreamWriter csvWriter = new StreamWriter("ids_report.csv", false))
            {
                // Write CSV header
                csvWriter.WriteLine("data-id");

                // Iterate over paragraphs and extract data-id attribute values
                for (int i = 0; i < paragraphs.Length; i++)
                {
                    Aspose.Html.HTMLElement paragraph = paragraphs[i] as Aspose.Html.HTMLElement;
                    if (paragraph != null)
                    {
                        string dataId = paragraph.GetAttribute("data-id");
                        if (!string.IsNullOrEmpty(dataId))
                        {
                            csvWriter.WriteLine(dataId);
                        }
                    }
                }
            }

            Console.WriteLine("Extraction completed. IDs saved to ids_report.csv");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}