// Load supplied local HTML with Sandbox.Scripts restrictions applied before loading and export existing static tables to JSON.

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML with a static table
            string htmlPath = Path.Combine(Path.GetTempPath(), "sample.html");
            string htmlContent = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<table id='tbl1'>
    <tr><th>Name</th><th>Age</th></tr>
    <tr><td>Alice</td><td>30</td></tr>
    <tr><td>Bob</td><td>25</td></tr>
</table>
<table>
    <tr><td>X</td><td>Y</td></tr>
    <tr><td>1</td><td>2</td></tr>
</table>
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Configure sandbox to allow only scripts (no network, etc.)
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            config.Security |= Aspose.Html.Sandbox.Scripts;

            // Load the HTML document with the sandbox configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config))
            {
                // Get all table elements
                Aspose.Html.Collections.HTMLCollection tables = document.GetElementsByTagName("table");

                // Build JSON representation
                StringBuilder jsonBuilder = new StringBuilder();
                jsonBuilder.Append('[');

                for (int t = 0; t < tables.Length; t++)
                {
                    Aspose.Html.HTMLTableElement table = tables[t] as Aspose.Html.HTMLTableElement;
                    if (table == null) continue;

                    jsonBuilder.Append('['); // start of one table

                    Aspose.Html.Collections.HTMLCollection rows = table.Rows;
                    for (int r = 0; r < rows.Length; r++)
                    {
                        Aspose.Html.HTMLTableRowElement row = rows[r] as Aspose.Html.HTMLTableRowElement;
                        if (row == null) continue;

                        jsonBuilder.Append('['); // start of one row

                        Aspose.Html.Collections.HTMLCollection cells = row.Cells;
                        for (int c = 0; c < cells.Length; c++)
                        {
                            Aspose.Html.HTMLTableCellElement cell = cells[c] as Aspose.Html.HTMLTableCellElement;
                            if (cell == null) continue;

                            // Escape double quotes in cell text
                            string cellText = cell.TextContent?.Replace("\\", "\\\\").Replace("\"", "\\\"") ?? "";
                            jsonBuilder.Append('\"').Append(cellText).Append('\"');

                            if (c < cells.Length - 1)
                                jsonBuilder.Append(',');
                        }

                        jsonBuilder.Append(']'); // end of row
                        if (r < rows.Length - 1)
                            jsonBuilder.Append(',');
                    }

                    jsonBuilder.Append(']'); // end of table
                    if (t < tables.Length - 1)
                        jsonBuilder.Append(',');
                }

                jsonBuilder.Append(']'); // end of all tables

                // Output JSON
                Console.WriteLine(jsonBuilder.ToString());
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}