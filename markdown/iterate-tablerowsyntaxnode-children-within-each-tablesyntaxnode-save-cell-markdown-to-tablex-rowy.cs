// Iterate TableRowSyntaxNode children within each TableSyntaxNode and save each row"s cell markdown to tableX_rowY.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing a table
            string htmlContent = "<html><body>" +
                                 "<table>" +
                                 "<tr><td>Cell 1</td><td>Cell 2</td></tr>" +
                                 "<tr><td>Cell 3</td><td>Cell 4</td></tr>" +
                                 "</table>" +
                                 "</body></html>";

            // Load HTML document from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all table elements
            HTMLCollection tables = document.GetElementsByTagName("table");
            int tableIndex = 0;

            foreach (var tableNode in tables)
            {
                if (tableNode is Aspose.Html.HTMLTableElement table)
                {
                    // Get all rows within the current table
                    HTMLCollection rows = table.GetElementsByTagName("tr");
                    int rowIndex = 0;

                    foreach (var rowNode in rows)
                    {
                        if (rowNode is Aspose.Html.HTMLTableRowElement row)
                        {
                            // Get all cells within the current row
                            HTMLCollection cells = row.GetElementsByTagName("td");
                            List<string> cellTexts = new List<string>();

                            foreach (var cellNode in cells)
                            {
                                if (cellNode is Aspose.Html.HTMLTableCellElement cell)
                                {
                                    string text = cell.TextContent?.Trim() ?? string.Empty;
                                    cellTexts.Add(text);
                                }
                            }

                            // Create markdown representation of the row
                            string markdownLine = string.Join(" | ", cellTexts);

                            // Save markdown to file
                            string fileName = $"table{tableIndex}_row{rowIndex}.txt";
                            File.WriteAllText(fileName, markdownLine);

                            rowIndex++;
                        }
                    }

                    tableIndex++;
                }
            }

            Console.WriteLine("Table rows have been saved as markdown files.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}