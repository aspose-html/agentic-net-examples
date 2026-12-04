// Load an HTML file, evaluate XPathResultType.Any expression "//table//tr[position()=3]" XPath, collect cell values, and save.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "extracted_cells.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample Table</title></head>
<body>
<table>
    <tr><td>A1</td><td>B1</td><td>C1</td></tr>
    <tr><td>A2</td><td>B2</td><td>C2</td></tr>
    <tr><td>A3</td><td>B3</td><td>C3</td></tr>
    <tr><td>A4</td><td>B4</td><td>C4</td></tr>
</table>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to select the third <tr> of any table
            var xpathResult = document.Evaluate(
                "//table//tr[position()=3]",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            // Collect cell values from the selected rows
            var rowsData = new List<List<string>>();
            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                if (node is Aspose.Html.HTMLTableRowElement row)
                {
                    var cells = row.Cells;
                    var cellValues = new List<string>();
                    for (int i = 0; i < cells.Length; i++)
                    {
                        var cellNode = cells[i];
                        if (cellNode is Aspose.Html.HTMLTableCellElement cell)
                        {
                            string text = cell.TextContent?.Trim() ?? string.Empty;
                            cellValues.Add(text);
                        }
                    }
                    rowsData.Add(cellValues);
                }
            }

            // Save the extracted cell values to a text file (CSV format)
            using (var writer = new StreamWriter(outputPath))
            {
                foreach (var rowValues in rowsData)
                {
                    writer.WriteLine(string.Join(",", rowValues));
                }
            }

            Console.WriteLine($"Extraction completed. Results saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}