// For a supplied Markdown document, use a TreeWalker with TypeFilter<TableSyntaxNode> to locate tables and export each table"s rows as CSV files.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample markdown file
            string sourcePath = "sample.md";
            string markdownContent = "# Sample Document\r\n\r\n" +
                                     "| Header1 | Header2 |\r\n" +
                                     "|---------|---------|\r\n" +
                                     "| Row1Col1 | Row1Col2 |\r\n" +
                                     "| Row2Col1 | Row2Col2 |\r\n";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Create a TreeWalker that filters only table elements
            INodeFilter filter = new TableNodeFilter();
            ITreeWalker walker = document.CreateTreeWalker(
                document,
                NodeFilter.SHOW_ELEMENT,
                filter);

            int tableIndex = 0;
            Node node;
            while ((node = walker.NextNode()) != null)
            {
                if (node is Aspose.Html.HTMLTableElement table)
                {
                    tableIndex++;
                    string csvPath = $"table{tableIndex}.csv";
                    using (StreamWriter writer = new StreamWriter(csvPath))
                    {
                        for (int r = 0; r < table.Rows.Length; r++)
                        {
                            Aspose.Html.HTMLTableRowElement row = (Aspose.Html.HTMLTableRowElement)table.Rows[r];
                            List<string> cells = new List<string>();
                            for (int c = 0; c < row.Cells.Length; c++)
                            {
                                Aspose.Html.HTMLTableCellElement cell = (Aspose.Html.HTMLTableCellElement)row.Cells[c];
                                string text = cell.TextContent ?? string.Empty;
                                // Escape double quotes for CSV
                                text = text.Replace("\"", "\"\"");
                                cells.Add($"\"{text}\"");
                            }
                            writer.WriteLine(string.Join(",", cells));
                        }
                    }
                    Console.WriteLine($"Exported table {tableIndex} to {csvPath}");
                }
            }

            if (tableIndex == 0)
            {
                Console.WriteLine("No tables found in the markdown document.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Node filter that accepts only HTMLTableElement nodes
class TableNodeFilter : Aspose.Html.Dom.Traversal.INodeFilter
{
    public short AcceptNode(Node n)
    {
        if (n is Aspose.Html.HTMLTableElement)
        {
            return NodeFilter.FILTER_ACCEPT;
        }
        // Skip non-table elements but continue traversal
        return NodeFilter.FILTER_SKIP;
    }
}