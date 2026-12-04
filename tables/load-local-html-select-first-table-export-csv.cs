// Load a local HTML file, select the first table with QuerySelector("table"), and export to CSV.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output file paths
            string inputPath = "sample.html";
            string outputPath = "output.csv";

            // Create a minimal HTML file with a table if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample Table</title></head>
<body>
<table>
    <tr><th>Name</th><th>Age</th></tr>
    <tr><td>Alice</td><td>30</td></tr>
    <tr><td>Bob</td><td>25</td></tr>
</table>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select the first table element
            Aspose.Html.Dom.Element element = document.QuerySelector("table");
            if (element == null || !(element is Aspose.Html.HTMLTableElement table))
            {
                Console.WriteLine("No table found in the HTML document.");
                return;
            }

            // Prepare to write CSV
            using (var writer = new StreamWriter(outputPath))
            {
                // Get all rows in the table
                Aspose.Html.Collections.HTMLCollection rows = table.GetElementsByTagName("tr");
                foreach (var rowNode in rows)
                {
                    if (rowNode is Aspose.Html.HTMLTableRowElement row)
                    {
                        // Get all cells in the current row
                        Aspose.Html.Collections.HTMLCollection cells = row.Cells;
                        bool first = true;
                        foreach (var cellNode in cells)
                        {
                            if (cellNode is Aspose.Html.HTMLTableCellElement cell)
                            {
                                string text = cell.TextContent?.Trim() ?? string.Empty;
                                // Simple CSV escaping for commas and quotes
                                if (text.Contains("\""))
                                    text = text.Replace("\"", "\"\"");
                                if (text.Contains(",") || text.Contains("\""))
                                    text = $"\"{text}\"";

                                if (!first)
                                    writer.Write(",");
                                writer.Write(text);
                                first = false;
                            }
                        }
                        writer.WriteLine();
                    }
                }
            }

            Console.WriteLine($"Table exported to CSV successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}