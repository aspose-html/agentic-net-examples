// Convert an HTML table into a JSON array preserving column headers as object keys.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing a table
            string htmlContent = @"
                <html>
                <body>
                    <table>
                        <tr><th>Name</th><th>Age</th><th>City</th></tr>
                        <tr><td>Alice</td><td>30</td><td>New York</td></tr>
                        <tr><td>Bob</td><td>25</td><td>London</td></tr>
                        <tr><td>Charlie</td><td>35</td><td>Paris</td></tr>
                    </table>
                </body>
                </html>";

            // Load HTML from string (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find all tables in the document
            Aspose.Html.Collections.HTMLCollection tables = document.GetElementsByTagName("table");

            foreach (var tableNode in tables)
            {
                if (tableNode is Aspose.Html.HTMLTableElement table)
                {
                    // Get all rows
                    Aspose.Html.Collections.HTMLCollection rows = table.GetElementsByTagName("tr");
                    if (rows.Length == 0) continue;

                    // Extract header cells from the first row
                    var headerRowNode = rows[0];
                    if (!(headerRowNode is Aspose.Html.HTMLTableRowElement headerRow)) continue;

                    var headerCells = headerRow.Cells;
                    List<string> headers = new List<string>();
                    foreach (var headerCell in headerCells)
                    {
                        string headerText = headerCell.TextContent?.Trim() ?? string.Empty;
                        headers.Add(headerText);
                    }

                    // Extract data rows
                    List<Dictionary<string, string>> rowsData = new List<Dictionary<string, string>>();
                    for (int i = 1; i < rows.Length; i++)
                    {
                        if (rows[i] is Aspose.Html.HTMLTableRowElement dataRow)
                        {
                            var cells = dataRow.Cells;
                            Dictionary<string, string> rowDict = new Dictionary<string, string>();
                            for (int j = 0; j < Math.Min(headers.Count, cells.Length); j++)
                            {
                                string cellText = cells[j].TextContent?.Trim() ?? string.Empty;
                                rowDict[headers[j]] = cellText;
                            }
                            rowsData.Add(rowDict);
                        }
                    }

                    // Serialize to JSON
                    string json = JsonSerializer.Serialize(rowsData, new JsonSerializerOptions { WriteIndented = true });

                    // Output JSON to a file
                    string outputPath = "output.json";
                    File.WriteAllText(outputPath, json);
                    Console.WriteLine($"JSON array has been written to '{outputPath}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}