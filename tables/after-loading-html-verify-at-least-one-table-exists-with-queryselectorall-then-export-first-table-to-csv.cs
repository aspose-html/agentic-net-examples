// After loading HTML, verify at least one table exists with QuerySelectorAll, then export the first table to CSV.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with a table
            string htmlContent = @"
                <html>
                    <body>
                        <table>
                            <tr><th>Name</th><th>Age</th></tr>
                            <tr><td>Alice</td><td>30</td></tr>
                            <tr><td>Bob</td><td>25</td></tr>
                        </table>
                    </body>
                </html>";

            // Load HTML from string (use two-argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find all tables using QuerySelectorAll
            var tablesNodeList = document.QuerySelectorAll("table");
            if (tablesNodeList == null || tablesNodeList.Length == 0)
            {
                Console.WriteLine("No tables found in the document.");
                return;
            }

            // Get the first table element
            var firstTableNode = tablesNodeList[0];
            var table = firstTableNode as Aspose.Html.HTMLTableElement;
            if (table == null)
            {
                Console.WriteLine("The first node is not a table element.");
                return;
            }

            // Build CSV content from the table
            var sb = new System.Text.StringBuilder();
            var rows = table.Rows; // HTMLCollection of rows
            for (int i = 0; i < rows.Length; i++)
            {
                var row = rows[i] as Aspose.Html.HTMLTableRowElement;
                if (row == null) continue;

                var cells = row.Cells; // HTMLCollection of cells
                for (int j = 0; j < cells.Length; j++)
                {
                    var cell = cells[j] as Aspose.Html.HTMLTableCellElement;
                    if (cell == null) continue;

                    string text = cell.TextContent?.Trim() ?? string.Empty;
                    bool mustQuote = text.Contains(",") || text.Contains("\"") || text.Contains("\r") || text.Contains("\n");
                    if (mustQuote)
                    {
                        text = text.Replace("\"", "\"\"");
                        text = $"\"{text}\"";
                    }
                    sb.Append(text);
                    if (j < cells.Length - 1)
                        sb.Append(",");
                }
                sb.AppendLine();
            }

            // Save CSV to file
            string csvPath = "table_output.csv";
            System.IO.File.WriteAllText(csvPath, sb.ToString());

            Console.WriteLine($"CSV exported successfully to '{csvPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}