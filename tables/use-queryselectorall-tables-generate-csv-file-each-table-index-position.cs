// Use QuerySelectorAll to locate tables, then generate a CSV file for each table named by its index position.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with tables
            string htmlContent = "<html><body>" +
                                 "<table><tr><td>Header1</td><td>Header2</td></tr>" +
                                 "<tr><td>Row1Col1</td><td>Row1Col2</td></tr></table>" +
                                 "<table><tr><td>A</td></tr></table>" +
                                 "</body></html>";

            // Load HTML from string
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Output directory for CSV files
                string outputDir = "output";
                Directory.CreateDirectory(outputDir);

                // Locate all tables using QuerySelectorAll
                Aspose.Html.Collections.NodeList tables = document.QuerySelectorAll("table");

                for (int i = 0; i < tables.Length; i++)
                {
                    Node tableNode = tables[i];
                    if (tableNode is HTMLTableElement table)
                    {
                        // Get all rows in the table
                        HTMLCollection rows = table.GetElementsByTagName("tr");

                        string csvPath = Path.Combine(outputDir, $"table_{i}.csv");
                        using (StreamWriter writer = new StreamWriter(csvPath))
                        {
                            for (int r = 0; r < rows.Length; r++)
                            {
                                Node rowNode = rows[r];
                                if (rowNode is HTMLTableRowElement row)
                                {
                                    // Get all cells in the row
                                    HTMLCollection cells = row.Cells;
                                    List<string> cellValues = new List<string>();

                                    for (int c = 0; c < cells.Length; c++)
                                    {
                                        if (cells[c] is HTMLTableCellElement cell)
                                        {
                                            string text = cell.TextContent?.Trim() ?? string.Empty;

                                            // Simple CSV escaping
                                            if (text.Contains("\""))
                                                text = text.Replace("\"", "\"\"");
                                            if (text.Contains(",") || text.Contains("\"") || text.Contains("\n"))
                                                text = $"\"{text}\"";

                                            cellValues.Add(text);
                                        }
                                    }

                                    writer.WriteLine(string.Join(",", cellValues));
                                }
                            }
                        }

                        Console.WriteLine($"Table {i} saved to {csvPath}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}