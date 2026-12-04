// Load an HTML document, filter tables with CSS selector "article table", and save filtered data as JSON.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<article>
    <h2>First Table</h2>
    <table>
        <tr><td>Apple</td><td>Red</td></tr>
        <tr><td>Banana</td><td>Yellow</td></tr>
    </table>
    <h2>Second Table</h2>
    <table>
        <tr><td>Car</td><td>Blue</td></tr>
        <tr><td>Bike</td><td>Green</td></tr>
    </table>
</article>
<div>
    <table>
        <tr><td>Outside</td></tr>
    </table>
</div>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select tables inside <article>
            var nodeList = document.QuerySelectorAll("article table");
            var tablesData = new List<List<List<string>>>();

            foreach (var node in nodeList)
            {
                if (node is Aspose.Html.HTMLTableElement table)
                {
                    var rowsData = new List<List<string>>();
                    Aspose.Html.Collections.HTMLCollection rows = table.Rows;
                    foreach (var rowNode in rows)
                    {
                        if (rowNode is Aspose.Html.HTMLTableRowElement row)
                        {
                            var cellsData = new List<string>();
                            Aspose.Html.Collections.HTMLCollection cells = row.Cells;
                            foreach (var cellNode in cells)
                            {
                                if (cellNode is Aspose.Html.HTMLTableCellElement cell)
                                {
                                    string text = cell.TextContent?.Trim() ?? string.Empty;
                                    cellsData.Add(text);
                                }
                            }
                            rowsData.Add(cellsData);
                        }
                    }
                    tablesData.Add(rowsData);
                }
            }

            // Serialize to JSON
            string json = JsonSerializer.Serialize(tablesData, new JsonSerializerOptions { WriteIndented = true });

            // Save JSON file
            string outputPath = "tables.json";
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Extracted {tablesData.Count} table(s) and saved JSON to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}