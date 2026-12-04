// Extract TextContent from supplied local HTML table cells, normalize whitespace while preserving inline text, and save CSV.

using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal HTML file with a table
            string htmlPath = "sample.html";
            string htmlContent = @"<html><body><table>
<tr><td>  First   cell </td><td>Second&nbsp;cell</td></tr>
<tr><td>Third   cell</td><td>   Fourth cell   </td></tr>
</table></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document from the file
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Get all tables in the document
            Aspose.Html.Collections.HTMLCollection tables = document.GetElementsByTagName("table");
            var csvLines = new List<string>();

            for (int ti = 0; ti < tables.Length; ti++)
            {
                var table = (Aspose.Html.HTMLTableElement)tables[ti];
                Aspose.Html.Collections.HTMLCollection rows = table.GetElementsByTagName("tr");

                for (int ri = 0; ri < rows.Length; ri++)
                {
                    var row = (Aspose.Html.HTMLTableRowElement)rows[ri];
                    Aspose.Html.Collections.HTMLCollection cells = row.Cells;
                    var cellValues = new List<string>();

                    for (int ci = 0; ci < cells.Length; ci++)
                    {
                        var cell = (Aspose.Html.HTMLTableCellElement)cells[ci];
                        string text = cell.TextContent;

                        // Normalize whitespace: collapse multiple spaces/tabs/newlines to a single space and trim
                        string normalized = Regex.Replace(text, @"\s+", " ").Trim();

                        // Escape double quotes for CSV
                        string escaped = normalized.Replace("\"", "\"\"");
                        cellValues.Add($"\"{escaped}\"");
                    }

                    csvLines.Add(string.Join(",", cellValues));
                }
            }

            // Save the extracted data as CSV
            string csvPath = "output.csv";
            File.WriteAllLines(csvPath, csvLines);
            Console.WriteLine($"CSV file saved to: {csvPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}