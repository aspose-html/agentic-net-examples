// Extract cell text, replace multiple spaces with a single space, and write cleaned rows to a CSV file.

using System;
using System.IO;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a table
            string htmlContent = @"
                <html>
                    <body>
                        <table>
                            <tr>
                                <td>  Hello   World </td>
                                <td>  Foo   Bar </td>
                            </tr>
                            <tr>
                                <td>   Baz   </td>
                                <td>Qux</td>
                            </tr>
                        </table>
                    </body>
                </html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all tables in the document
            Aspose.Html.Collections.HTMLCollection tables = document.GetElementsByTagName("table");

            string csvPath = "output.csv";

            using (StreamWriter csvWriter = new StreamWriter(csvPath, false))
            {
                // Iterate through each table
                foreach (var tableNode in tables)
                {
                    if (tableNode is Aspose.Html.HTMLTableElement table)
                    {
                        // Get all rows in the current table
                        Aspose.Html.Collections.HTMLCollection rows = table.GetElementsByTagName("tr");

                        // Iterate through each row
                        foreach (var rowNode in rows)
                        {
                            if (rowNode is Aspose.Html.HTMLTableRowElement row)
                            {
                                // Get all cells in the current row
                                Aspose.Html.Collections.HTMLCollection cells = row.Cells;

                                var cleanedCells = new System.Collections.Generic.List<string>();

                                // Iterate through each cell
                                foreach (var cell in cells)
                                {
                                    string cellText = cell.TextContent?.Trim() ?? string.Empty;
                                    // Replace multiple whitespace characters with a single space
                                    string cleaned = Regex.Replace(cellText, @"\s+", " ");
                                    cleanedCells.Add(cleaned);
                                }

                                // Write the cleaned row to CSV
                                string csvLine = string.Join(",", cleanedCells);
                                csvWriter.WriteLine(csvLine);
                            }
                        }
                    }
                }
            }

            Console.WriteLine($"CSV file has been created at: {Path.GetFullPath(csvPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}