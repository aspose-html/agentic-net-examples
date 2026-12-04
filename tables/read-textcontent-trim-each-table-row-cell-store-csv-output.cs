// For each cell in a table row, read TextContent, apply Trim(), and store values in a CSV output.

using System;
using System.IO;
using System.Collections.Generic;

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
                        <tr><td>  Alice  </td><td> 30 </td><td> Engineer </td></tr>
                        <tr><td>Bob</td><td> 25 </td><td>Designer</td></tr>
                    </table>
                </body>
                </html>";

            // Load HTML from string (use two-argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Prepare CSV output
            string outputPath = "output.csv";
            using (var writer = new StreamWriter(outputPath))
            {
                // Get all tables
                Aspose.Html.Collections.HTMLCollection tables = document.GetElementsByTagName("table");
                foreach (var tableNode in tables)
                {
                    if (tableNode is Aspose.Html.HTMLTableElement table)
                    {
                        // Get rows within the table
                        Aspose.Html.Collections.HTMLCollection rows = table.GetElementsByTagName("tr");
                        foreach (var rowNode in rows)
                        {
                            if (rowNode is Aspose.Html.HTMLTableRowElement row)
                            {
                                // Get cells of the current row
                                Aspose.Html.Collections.HTMLCollection cells = row.Cells;
                                var values = new List<string>();
                                foreach (var cell in cells)
                                {
                                    string text = cell.TextContent?.Trim();
                                    // Simple CSV escaping for commas and quotes
                                    if (text != null && (text.Contains(",") || text.Contains("\"")))
                                    {
                                        text = $"\"{text.Replace("\"", "\"\"")}\"";
                                    }
                                    values.Add(text);
                                }

                                // Write CSV line
                                writer.WriteLine(string.Join(",", values));
                            }
                        }
                    }
                }
            }

            Console.WriteLine($"CSV file has been created at: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}