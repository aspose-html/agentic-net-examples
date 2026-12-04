// Extract header cells using QuerySelectorAll("th") and write the header row as the first line in a CSV file.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a table
            string htmlContent = @"
                <html>
                    <body>
                        <table>
                            <tr><th>Name</th><th>Age</th></tr>
                            <tr><td>Alice</td><td>30</td></tr>
                            <tr><td>Bob</td><td>25</td></tr>
                        </table>
                    </body>
                </html>";

            // Load HTML from string
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Select all header cells
            var headerNodes = document.QuerySelectorAll("th");

            var headerValues = new List<string>();
            foreach (var node in headerNodes)
            {
                if (node is Element element)
                {
                    string text = element.TextContent?.Trim() ?? string.Empty;
                    // Escape commas in the text if needed
                    if (text.Contains(","))
                        text = $"\"{text}\"";
                    headerValues.Add(text);
                }
            }

            // Prepare CSV line
            string csvHeaderLine = string.Join(",", headerValues);

            // Write to CSV file
            string outputPath = "output.csv";
            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine(csvHeaderLine);
            }

            Console.WriteLine($"Header row written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}