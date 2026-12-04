// Load an HTML file, use XPath "//table[@id='summary']//tr" to select rows, and export them to a JSON file.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "summary.json";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <table id='summary'>
        <tr><td>Header1</td><td>Header2</td></tr>
        <tr><td>Row1Col1</td><td>Row1Col2</td></tr>
        <tr><td>Row2Col1</td><td>Row2Col2</td></tr>
    </table>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select rows using CSS selector equivalent to the XPath "//table[@id='summary']//tr"
            Aspose.Html.Collections.NodeList rowNodes = document.QuerySelectorAll("table#summary tr");

            var tableData = new List<List<string>>();

            for (int i = 0; i < rowNodes.Length; i++)
            {
                if (rowNodes[i] is Aspose.Html.HTMLTableRowElement row)
                {
                    var cells = row.Cells;
                    var cellValues = new List<string>();
                    for (int j = 0; j < cells.Length; j++)
                    {
                        string text = cells[j].TextContent?.Trim();
                        cellValues.Add(text);
                    }
                    tableData.Add(cellValues);
                }
            }

            // Serialize to JSON
            string json = JsonSerializer.Serialize(tableData, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Extracted table rows have been saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}