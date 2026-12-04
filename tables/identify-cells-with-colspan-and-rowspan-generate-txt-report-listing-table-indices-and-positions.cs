// Identify cells with both colspan and rowspan, and generate a TXT report listing their table indices and positions.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            string html = @"
<html>
<body>
<table>
<tr><td colspan='2' rowspan='2'>A</td><td>B</td></tr>
<tr><td>C</td></tr>
<tr><td>D</td><td>E</td><td>F</td></tr>
</table>
<table>
<tr><td>G</td><td colspan='3' rowspan='3'>H</td></tr>
<tr><td>I</td></tr>
<tr><td>J</td></tr>
</table>
</body>
</html>";

            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Get all tables
            Aspose.Html.Collections.HTMLCollection tables = document.GetElementsByTagName("table");

            var reportBuilder = new StringBuilder();

            for (int t = 0; t < tables.Length; t++)
            {
                var tableNode = tables[t];
                if (tableNode is Aspose.Html.HTMLTableElement table)
                {
                    Aspose.Html.Collections.HTMLCollection rows = table.GetElementsByTagName("tr");
                    for (int r = 0; r < rows.Length; r++)
                    {
                        var rowNode = rows[r];
                        if (rowNode is Aspose.Html.HTMLTableRowElement row)
                        {
                            Aspose.Html.Collections.HTMLCollection cells = row.Cells;
                            for (int c = 0; c < cells.Length; c++)
                            {
                                var cell = cells[c] as Aspose.Html.HTMLTableCellElement;
                                if (cell != null && cell.ColSpan > 1 && cell.RowSpan > 1)
                                {
                                    reportBuilder.AppendLine(
                                        $"Table {t}, Row {r}, Cell {c}: colspan={cell.ColSpan}, rowspan={cell.RowSpan}");
                                }
                            }
                        }
                    }
                }
            }

            string reportPath = "report.txt";
            File.WriteAllText(reportPath, reportBuilder.ToString());

            Console.WriteLine($"Report written to {reportPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}