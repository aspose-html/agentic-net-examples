// Convert a markdown string to a MarkdownSyntaxTree, add a TableSyntaxNode with sample data, then save string_with_table.md.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new Markdown syntax tree
            var tree = new Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree();

            // Get the factory for creating syntax nodes
            var factory = tree.SyntaxFactory;

            // Create a table node
            var table = factory.Table();

            // Create header row
            var headerRow = factory.TableRow();

            var headerCell1 = factory.TableCell();
            headerCell1.AppendChild(factory.Text("Header 1"));
            var headerCell2 = factory.TableCell();
            headerCell2.AppendChild(factory.Text("Header 2"));

            headerRow.AppendChild(headerCell1);
            headerRow.AppendChild(headerCell2);
            table.AppendRow(headerRow);

            // Create a data row
            var dataRow = factory.TableRow();

            var dataCell1 = factory.TableCell();
            dataCell1.AppendChild(factory.Text("Cell 1"));
            var dataCell2 = factory.TableCell();
            dataCell2.AppendChild(factory.Text("Cell 2"));

            dataRow.AppendChild(dataCell1);
            dataRow.AppendChild(dataCell2);
            table.AppendRow(dataRow);

            // Append the table to the tree
            tree.AppendChild(table);

            // Save the markdown with the table to a file
            string savePath = "string_with_table.md";
            tree.Save(savePath);

            Console.WriteLine("Markdown file with table saved to: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}