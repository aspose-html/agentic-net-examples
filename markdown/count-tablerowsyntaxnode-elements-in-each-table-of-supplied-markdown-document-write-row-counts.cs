// For a supplied Markdown document, count TableRowSyntaxNode elements in each table and write the row counts to row_counts.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a sample markdown file with a table
            string markdownPath = "sample.md";
            string markdownContent = @"| Header1 | Header2 |
|---------|---------|
| Row1Col1 | Row1Col2 |
| Row2Col1 | Row2Col2 |
| Row3Col1 | Row3Col2 |";

            File.WriteAllText(markdownPath, markdownContent);

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Collect row counts for each table
            List<string> rowCountLines = new List<string>();
            HTMLCollection tables = document.GetElementsByTagName("table");
            foreach (var tableNode in tables)
            {
                if (tableNode is HTMLTableElement table)
                {
                    HTMLCollection rows = table.GetElementsByTagName("tr");
                    int rowCount = rows.Length;
                    rowCountLines.Add(rowCount.ToString());
                }
            }

            // Write the counts to row_counts.txt
            string outputPath = "row_counts.txt";
            File.WriteAllLines(outputPath, rowCountLines);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}