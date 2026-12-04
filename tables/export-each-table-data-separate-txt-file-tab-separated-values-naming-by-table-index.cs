// Export each table's data to a separate TXT file with tab-separated values, naming files by table index.

using System;
using System.Text;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with two tables
            string htmlContent = "<html><body>" +
                                 "<table>" +
                                 "<tr><td>R1C1</td><td>R1C2</td></tr>" +
                                 "<tr><td>R2C1</td><td>R2C2</td></tr>" +
                                 "</table>" +
                                 "<table>" +
                                 "<tr><td>A</td><td>B</td></tr>" +
                                 "<tr><td>C</td><td>D</td></tr>" +
                                 "</table>" +
                                 "</body></html>";

            // Load HTML document from inline content
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Get all table elements
            HTMLCollection tables = document.GetElementsByTagName("table");

            for (int i = 0; i < tables.Length; i++)
            {
                var tableNode = tables[i];
                if (tableNode is HTMLTableElement table)
                {
                    // Collect rows
                    HTMLCollection rows = table.GetElementsByTagName("tr");
                    StringBuilder sb = new StringBuilder();

                    foreach (var rowNode in rows)
                    {
                        if (rowNode is HTMLTableRowElement row)
                        {
                            HTMLCollection cells = row.Cells;
                            foreach (var cell in cells)
                            {
                                string text = cell.TextContent?.Trim();
                                sb.Append(text);
                                sb.Append('\t');
                            }
                            if (cells.Length > 0)
                            {
                                // Remove trailing tab
                                sb.Length--;
                            }
                            sb.AppendLine();
                        }
                    }

                    // Write to TXT file named by table index
                    string outputPath = $"table_{i}.txt";
                    File.WriteAllText(outputPath, sb.ToString());
                }
            }

            Console.WriteLine("Table data exported successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}