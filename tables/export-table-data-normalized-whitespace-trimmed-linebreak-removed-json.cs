// Export table data with normalized whitespace-trimmed and line-break removed-to a JSON file.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with a table
            string htmlContent = "<html><body>" +
                                 "<table>" +
                                 "<tr><td>  Cell 1 </td><td>Cell\n2</td></tr>" +
                                 "<tr><td>Cell   3</td><td>   Cell 4   </td></tr>" +
                                 "</table>" +
                                 "</body></html>";

            // Load HTML document from string
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Collection to hold all tables data
            List<List<List<string>>> allTables = new List<List<List<string>>>();

            // Get all table elements
            HTMLCollection tables = document.GetElementsByTagName("table");
            for (int t = 0; t < tables.Length; t++)
            {
                HTMLTableElement table = (HTMLTableElement)tables[t];
                List<List<string>> rowsData = new List<List<string>>();

                // Get all rows in the current table
                HTMLCollection rows = table.GetElementsByTagName("tr");
                for (int r = 0; r < rows.Length; r++)
                {
                    HTMLTableRowElement row = (HTMLTableRowElement)rows[r];
                    List<string> cellsData = new List<string>();

                    // Get all cells in the current row
                    HTMLCollection cells = row.Cells;
                    for (int c = 0; c < cells.Length; c++)
                    {
                        HTMLTableCellElement cell = (HTMLTableCellElement)cells[c];
                        string text = cell.TextContent;
                        // Normalize whitespace: trim and replace any whitespace sequence with a single space
                        string normalized = Regex.Replace(text, @"\s+", " ").Trim();
                        cellsData.Add(normalized);
                    }

                    rowsData.Add(cellsData);
                }

                allTables.Add(rowsData);
            }

            // Serialize the extracted data to JSON
            string json = JsonSerializer.Serialize(allTables, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to file
            string outputPath = "tables.json";
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Table data has been exported to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}