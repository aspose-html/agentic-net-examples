// Convert existing Markdown tables into plain text representations while preserving column alignment.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown with a table
            string markdownContent = @"# Sample Table
| Name   | Age | City        |
|--------|-----|-------------|
| Alice  | 30  | New York    |
| Bob    | 25  | Los Angeles |
| Charlie| 35  | Chicago     |";

            // Write markdown to a temporary file
            string sourcePath = "sample.md";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Prepare to collect plain‑text tables
            List<string> plainTables = new List<string>();

            // Get all <table> elements
            HTMLCollection tables = htmlDoc.GetElementsByTagName("table");
            for (int t = 0; t < tables.Length; t++)
            {
                Node tableNode = tables[t];
                if (tableNode is Aspose.Html.HTMLTableElement table)
                {
                    // Collect rows
                    List<List<string>> rows = new List<List<string>>();
                    HTMLCollection rowCollection = table.Rows;
                    for (int r = 0; r < rowCollection.Length; r++)
                    {
                        Node rowNode = rowCollection[r];
                        if (rowNode is Aspose.Html.HTMLTableRowElement row)
                        {
                            List<string> cells = new List<string>();
                            HTMLCollection cellCollection = row.Cells;
                            for (int c = 0; c < cellCollection.Length; c++)
                            {
                                Node cellNode = cellCollection[c];
                                if (cellNode is Aspose.Html.HTMLTableCellElement cell)
                                {
                                    // Trim cell text
                                    string text = cell.TextContent.Trim();
                                    cells.Add(text);
                                }
                            }
                            rows.Add(cells);
                        }
                    }

                    if (rows.Count == 0) continue;

                    // Determine column widths
                    int columnCount = rows[0].Count;
                    int[] colWidths = new int[columnCount];
                    foreach (var row in rows)
                    {
                        for (int i = 0; i < columnCount; i++)
                        {
                            int len = row[i].Length;
                            if (len > colWidths[i]) colWidths[i] = len;
                        }
                    }

                    // Build plain‑text table
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();

                    for (int r = 0; r < rows.Count; r++)
                    {
                        sb.Append("| ");
                        for (int i = 0; i < columnCount; i++)
                        {
                            string cell = rows[r][i];
                            sb.Append(cell.PadRight(colWidths[i]));
                            sb.Append(" | ");
                        }
                        sb.AppendLine();

                        // After header row, add separator
                        if (r == 0)
                        {
                            sb.Append("| ");
                            for (int i = 0; i < columnCount; i++)
                            {
                                sb.Append(new string('-', colWidths[i]));
                                sb.Append(" | ");
                            }
                            sb.AppendLine();
                        }
                    }

                    plainTables.Add(sb.ToString());
                }
            }

            // Write result to output file
            string outputPath = "plain_tables.txt";
            File.WriteAllText(outputPath, string.Join(Environment.NewLine, plainTables));

            // Print to console
            Console.WriteLine("Plain‑text tables generated:");
            Console.WriteLine(File.ReadAllText(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}