// Identify cells with rowspan attributes, duplicate their content across rows, and save the adjusted table as JSON.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a table that contains a cell with rowspan
            string htmlContent = @"
                <html>
                <body>
                    <table border='1'>
                        <tr>
                            <td>Header 1</td>
                            <td>Header 2</td>
                            <td>Header 3</td>
                        </tr>
                        <tr>
                            <td rowspan='2'>Rowspan Cell</td>
                            <td>Row 1, Cell 2</td>
                            <td>Row 1, Cell 3</td>
                        </tr>
                        <tr>
                            <td>Row 2, Cell 2</td>
                            <td>Row 2, Cell 3</td>
                        </tr>
                    </table>
                </body>
                </html>";

            // Load HTML document from string (use two‑argument constructor)
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Get all tables in the document
            HTMLCollection tables = document.GetElementsByTagName("table");

            // Process each table
            foreach (var tableNode in tables)
            {
                if (tableNode is HTMLTableElement table)
                {
                    // Get rows of the table
                    HTMLCollection rows = table.GetElementsByTagName("tr");

                    // List to hold expanded table data
                    List<List<string>> expandedTable = new List<List<string>>();

                    // Dictionary to keep pending rowspan values
                    var pending = new Dictionary<(int row, int col), (int remaining, string text)>();

                    for (int r = 0; r < rows.Length; r++)
                    {
                        var row = (HTMLTableRowElement)rows[r];
                        HTMLCollection cells = row.Cells;
                        List<string> rowData = new List<string>();
                        int colIndex = 0;

                        // Fill pending cells before processing current cells
                        while (pending.TryGetValue((r, colIndex), out var pendingInfo))
                        {
                            rowData.Add(pendingInfo.text);
                            if (pendingInfo.remaining > 1)
                            {
                                pending[(r + 1, colIndex)] = (pendingInfo.remaining - 1, pendingInfo.text);
                            }
                            pending.Remove((r, colIndex));
                            colIndex++;
                        }

                        for (int c = 0; c < cells.Length; c++)
                        {
                            // Fill any pending cells that may appear before this cell
                            while (pending.TryGetValue((r, colIndex), out var preInfo))
                            {
                                rowData.Add(preInfo.text);
                                if (preInfo.remaining > 1)
                                {
                                    pending[(r + 1, colIndex)] = (preInfo.remaining - 1, preInfo.text);
                                }
                                pending.Remove((r, colIndex));
                                colIndex++;
                            }

                            var cell = (HTMLTableCellElement)cells[c];
                            string text = cell.TextContent?.Trim() ?? string.Empty;

                            // Determine rowspan (default 1)
                            int rowspan = 1;
                            string rsAttr = cell.GetAttribute("rowspan");
                            if (!string.IsNullOrEmpty(rsAttr) && int.TryParse(rsAttr, out int rsVal) && rsVal > 1)
                            {
                                rowspan = rsVal;
                            }

                            // Add current cell text
                            rowData.Add(text);

                            // Register pending rows for rowspan > 1
                            if (rowspan > 1)
                            {
                                for (int rr = 1; rr < rowspan; rr++)
                                {
                                    var key = (r + rr, colIndex);
                                    pending[key] = (rowspan - rr, text);
                                }
                            }

                            colIndex++;
                        }

                        // After all cells, fill any remaining pending cells for this row
                        while (pending.TryGetValue((r, colIndex), out var postInfo))
                        {
                            rowData.Add(postInfo.text);
                            if (postInfo.remaining > 1)
                            {
                                pending[(r + 1, colIndex)] = (postInfo.remaining - 1, postInfo.text);
                            }
                            pending.Remove((r, colIndex));
                            colIndex++;
                        }

                        expandedTable.Add(rowData);
                    }

                    // Serialize expanded table to JSON
                    string json = JsonSerializer.Serialize(expandedTable, new JsonSerializerOptions { WriteIndented = true });

                    // Save JSON to file
                    string outputPath = "table_output.json";
                    File.WriteAllText(outputPath, json);
                    Console.WriteLine($"Table data with expanded rowspans saved to: {Path.GetFullPath(outputPath)}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}