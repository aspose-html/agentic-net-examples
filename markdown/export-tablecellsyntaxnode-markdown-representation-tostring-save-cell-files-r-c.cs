// Export each TableCellSyntaxNode"s markdown representation by calling ToString() and save each cell to files named cell_R_C.txt.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            string outputDir = "output";
            if (!Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);

            var tree = new Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree();

            var table = tree.SyntaxFactory.Table();

            var cellMatrix = new List<List<Aspose.Html.Toolkit.Markdown.Syntax.TableCellSyntaxNode>>();

            // Header row
            var headerRow = tree.SyntaxFactory.TableRow();
            var headerCells = new List<Aspose.Html.Toolkit.Markdown.Syntax.TableCellSyntaxNode>();
            for (int c = 0; c < 3; c++)
            {
                var cell = tree.SyntaxFactory.TableCell();
                var para = tree.SyntaxFactory.Paragraph();
                var text = tree.SyntaxFactory.Text($"Header {c + 1}");
                para.AppendChild(text);
                cell.AppendChild(para);
                headerRow.AppendChild(cell);
                headerCells.Add(cell);
            }
            table.AppendRow(headerRow);
            cellMatrix.Add(headerCells);

            // Body rows (2 rows)
            for (int r = 0; r < 2; r++)
            {
                var row = tree.SyntaxFactory.TableRow();
                var rowCells = new List<Aspose.Html.Toolkit.Markdown.Syntax.TableCellSyntaxNode>();
                for (int c = 0; c < 3; c++)
                {
                    var cell = tree.SyntaxFactory.TableCell();
                    var para = tree.SyntaxFactory.Paragraph();
                    var text = tree.SyntaxFactory.Text($"R{r + 1}C{c + 1}");
                    para.AppendChild(text);
                    cell.AppendChild(para);
                    row.AppendChild(cell);
                    rowCells.Add(cell);
                }
                table.AppendRow(row);
                cellMatrix.Add(rowCells);
            }

            // Export each cell to a file
            for (int i = 0; i < cellMatrix.Count; i++)
            {
                var row = cellMatrix[i];
                for (int j = 0; j < row.Count; j++)
                {
                    var cell = row[j];
                    string cellText = cell.ToString();
                    string filePath = Path.Combine(outputDir, $"cell_{i}_{j}.txt");
                    File.WriteAllText(filePath, cellText);
                }
            }

            Console.WriteLine("Cell export completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}