// Extract table header rows using QuerySelectorAll("th") and save the headers alone to a CSV file.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing a table with header cells
            string htmlContent = @"
                <html>
                    <body>
                        <table>
                            <tr><th>Header1</th><th>Header2</th><th>Header3</th></tr>
                            <tr><td>Data1</td><td>Data2</td><td>Data3</td></tr>
                        </table>
                    </body>
                </html>";

            // Load HTML from the string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all <th> elements
            Aspose.Html.Collections.NodeList headerNodes = document.QuerySelectorAll("th");

            var headers = new List<string>();
            foreach (Aspose.Html.Dom.Node node in headerNodes)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    headers.Add(element.TextContent.Trim());
                }
            }

            // Prepare CSV line (comma‑separated headers)
            string csvLine = string.Join(",", headers);

            // Save to CSV file
            string outputPath = "headers.csv";
            File.WriteAllLines(outputPath, new[] { csvLine });

            Console.WriteLine($"Headers extracted and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}