// Extract table data from HTML tables and export each table to a separate CSV file.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string html = "<html><body>" +
                "<table><tr><td>Header1</td><td>Header2</td></tr>" +
                "<tr><td>Row1Col1</td><td>Row1Col2</td></tr></table>" +
                "<table><tr><td>A</td><td>B</td></tr>" +
                "<tr><td>C</td><td>D</td></tr></table>" +
                "</body></html>";

            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var tables = document.GetElementsByTagName("table");
            int tableIndex = 1;

            foreach (var tableNode in tables)
            {
                if (tableNode is Aspose.Html.HTMLTableElement table)
                {
                    var rows = table.GetElementsByTagName("tr");
                    var sb = new System.Text.StringBuilder();

                    foreach (var rowNode in rows)
                    {
                        if (rowNode is Aspose.Html.HTMLTableRowElement row)
                        {
                            var cells = row.Cells;
                            var cellValues = new System.Collections.Generic.List<string>();

                            foreach (var cell in cells)
                            {
                                string text = cell.TextContent?.Trim();

                                if (text != null && text.Contains("\""))
                                {
                                    text = text.Replace("\"", "\"\"");
                                }

                                if (text != null && (text.Contains(",") || text.Contains("\"")))
                                {
                                    text = $"\"{text}\"";
                                }

                                cellValues.Add(text ?? string.Empty);
                            }

                            sb.AppendLine(string.Join(",", cellValues));
                        }
                    }

                    string csvPath = $"Table{tableIndex}.csv";
                    System.IO.File.WriteAllText(csvPath, sb.ToString());
                    System.Console.WriteLine($"Table {tableIndex} exported to {csvPath}");
                    tableIndex++;
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}