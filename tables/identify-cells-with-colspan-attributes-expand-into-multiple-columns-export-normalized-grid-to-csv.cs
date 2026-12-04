// Identify cells with colspan attributes, expand them into multiple columns, and export the normalized grid to CSV.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with colspan
            string html = @"<html><body><table border='1'>
<tr><th>Name</th><th colspan='2'>Contact</th></tr>
<tr><td>John</td><td>Email</td><td>Phone</td></tr>
<tr><td>Jane</td><td colspan='2'>jane@example.com</td></tr>
</table></body></html>";

            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Get all tables
            Aspose.Html.Collections.HTMLCollection tables = document.GetElementsByTagName("table");

            foreach (var tableNode in tables)
            {
                if (tableNode is Aspose.Html.HTMLTableElement table)
                {
                    // Collect rows data
                    Aspose.Html.Collections.HTMLCollection rows = table.GetElementsByTagName("tr");
                    var allRows = new List<List<string>>();
                    int maxColumns = 0;

                    foreach (var rowNode in rows)
                    {
                        if (rowNode is Aspose.Html.HTMLTableRowElement row)
                        {
                            Aspose.Html.Collections.HTMLCollection cells = row.Cells;
                            var rowData = new List<string>();

                            for (int i = 0; i < cells.Length; i++)
                            {
                                var cell = (Aspose.Html.HTMLTableCellElement)cells[i];
                                string cellText = cell.TextContent?.Trim() ?? "";

                                int colspan = 1;
                                string colspanAttr = cell.GetAttribute("colspan");
                                if (!string.IsNullOrEmpty(colspanAttr) && int.TryParse(colspanAttr, out int cs) && cs > 1)
                                {
                                    colspan = cs;
                                }

                                for (int c = 0; c < colspan; c++)
                                {
                                    rowData.Add(cellText);
                                }
                            }

                            allRows.Add(rowData);
                            if (rowData.Count > maxColumns)
                                maxColumns = rowData.Count;
                        }
                    }

                    // Export to CSV
                    string csvPath = "output.csv";
                    using (var csvWriter = new StreamWriter(csvPath, false))
                    {
                        foreach (var rowData in allRows)
                        {
                            // Pad rows to have equal column count
                            for (int i = rowData.Count; i < maxColumns; i++)
                            {
                                rowData.Add(string.Empty);
                            }

                            string line = string.Join(",", rowData);
                            csvWriter.WriteLine(line);
                        }
                    }

                    Console.WriteLine($"CSV file saved to: {Path.GetFullPath(csvPath)}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}