// Convert extracted table data to a JSON array of objects using column names as keys, then save.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Html;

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
                        <tr><th>Name</th><th>Age</th><th>City</th></tr>
                        <tr><td>Alice</td><td>30</td><td>New York</td></tr>
                        <tr><td>Bob</td><td>25</td><td>London</td></tr>
                        <tr><td>Charlie</td><td>35</td><td>Paris</td></tr>
                    </table>
                </body>
                </html>";

            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find tables
            Aspose.Html.Collections.HTMLCollection tables = document.GetElementsByTagName("table");
            if (tables.Length == 0)
            {
                Console.WriteLine("No tables found in the document.");
                return;
            }

            // Process the first table (can be extended for multiple tables)
            var tableNode = tables[0];
            if (!(tableNode is Aspose.Html.HTMLTableElement table))
            {
                Console.WriteLine("The first table node is not a valid HTMLTableElement.");
                return;
            }

            // Get all rows
            Aspose.Html.Collections.HTMLCollection rows = table.GetElementsByTagName("tr");
            if (rows.Length < 2)
            {
                Console.WriteLine("Table does not contain enough rows to extract data.");
                return;
            }

            // Extract header names from the first row
            var headerRowNode = rows[0];
            if (!(headerRowNode is Aspose.Html.HTMLTableRowElement headerRow))
            {
                Console.WriteLine("Header row is not a valid HTMLTableRowElement.");
                return;
            }

            var headerCells = headerRow.Cells;
            var columnNames = new List<string>();
            for (int i = 0; i < headerCells.Length; i++)
            {
                var cell = headerCells[i];
                string text = cell.TextContent?.Trim() ?? string.Empty;
                columnNames.Add(text);
            }

            // Extract data rows
            var dataList = new List<Dictionary<string, string>>();
            for (int r = 1; r < rows.Length; r++)
            {
                var rowNode = rows[r];
                if (!(rowNode is Aspose.Html.HTMLTableRowElement dataRow))
                    continue;

                var cells = dataRow.Cells;
                var rowDict = new Dictionary<string, string>();
                for (int c = 0; c < Math.Min(cells.Length, columnNames.Count); c++)
                {
                    var cell = cells[c];
                    string cellText = cell.TextContent?.Trim() ?? string.Empty;
                    rowDict[columnNames[c]] = cellText;
                }
                dataList.Add(rowDict);
            }

            // Serialize to JSON
            string jsonString = JsonSerializer.Serialize(dataList, new JsonSerializerOptions { WriteIndented = true });

            // Save JSON to file
            string jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "tableData.json");
            File.WriteAllText(jsonPath, jsonString);

            Console.WriteLine($"Table data has been saved to: {jsonPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}