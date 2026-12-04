// Add a TableRow with three TableCellSyntaxNode children to an existing table using SyntaxFactory, then save row_added.md.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new Markdown syntax tree
            var tree = new Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree();

            // Create a table node using the factory and add it to the tree
            var table = tree.SyntaxFactory.Table();
            tree.AppendChild(table);

            // Create a new table row using the factory
            var row = tree.SyntaxFactory.TableRow();

            // Add three table cells to the row
            for (int i = 0; i < 3; i++)
            {
                var cell = tree.SyntaxFactory.TableCell();
                var text = tree.SyntaxFactory.Text($"Cell {i + 1}");
                cell.AppendChild(text);
                row.AppendChild(cell);
            }

            // Append the row to the table
            table.AppendChild(row);

            // Save the modified markdown to a file
            tree.Save("row_added.md");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}