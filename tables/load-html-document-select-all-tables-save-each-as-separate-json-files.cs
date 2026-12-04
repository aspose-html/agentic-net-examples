// Load an HTML document, select all tables using QuerySelectorAll("table"), and save each as separate JSON files.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Html;
using Aspose.Html.Collections;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare a sample HTML file with tables if it does not exist.
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <table>
        <tr><th>Header1</th><th>Header2</th></tr>
        <tr><td>Row1Col1</td><td>Row1Col2</td></tr>
        <tr><td>Row2Col1</td><td>Row2Col2</td></tr>
    </table>
    <table>
        <tr><th>Name</th><th>Age</th></tr>
        <tr><td>Alice</td><td>30</td></tr>
        <tr><td>Bob</td><td>25</td></tr>
    </table>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document.
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all table elements.
            Aspose.Html.Collections.NodeList tables = document.QuerySelectorAll("table");

            for (int i = 0; i < tables.Length; i++)
            {
                Aspose.Html.HTMLElement table = tables[i] as Aspose.Html.HTMLElement;
                if (table == null) continue;

                // Extract rows.
                Aspose.Html.Collections.NodeList rows = table.QuerySelectorAll("tr");
                var tableData = new List<List<string>>();

                for (int r = 0; r < rows.Length; r++)
                {
                    Aspose.Html.HTMLElement row = rows[r] as Aspose.Html.HTMLElement;
                    if (row == null) continue;

                    // Extract cells (both th and td).
                    Aspose.Html.Collections.NodeList cells = row.QuerySelectorAll("th, td");
                    var rowData = new List<string>();

                    for (int c = 0; c < cells.Length; c++)
                    {
                        Aspose.Html.HTMLElement cell = cells[c] as Aspose.Html.HTMLElement;
                        if (cell != null)
                        {
                            rowData.Add(cell.TextContent);
                        }
                    }

                    tableData.Add(rowData);
                }

                // Serialize table data to JSON.
                string json = JsonSerializer.Serialize(tableData, new JsonSerializerOptions { WriteIndented = true });

                // Save JSON to a file.
                string outputPath = $"table_{i + 1}.json";
                File.WriteAllText(outputPath, json);
                Console.WriteLine($"Saved table {i + 1} to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}