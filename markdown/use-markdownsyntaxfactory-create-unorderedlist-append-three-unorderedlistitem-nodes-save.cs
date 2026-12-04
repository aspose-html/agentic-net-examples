// Use MarkdownSyntaxFactory to create an UnorderedList node and append three UnorderedListItem nodes, then save.

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.md";

            // Create a markdown syntax tree
            var tree = new Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxTree();

            // Get the factory
            var factory = tree.SyntaxFactory;

            // Create unordered list
            Aspose.Html.Toolkit.Markdown.Syntax.MarkdownSyntaxNode ul = factory.UnorderedList();

            // Create list items
            var li1 = factory.UnorderedListItem("-");
            li1.AppendChild(factory.Text("First item"));
            ul.AppendChild(li1);

            var li2 = factory.UnorderedListItem("-");
            li2.AppendChild(factory.Text("Second item"));
            ul.AppendChild(li2);

            var li3 = factory.UnorderedListItem("-");
            li3.AppendChild(factory.Text("Third item"));
            ul.AppendChild(li3);

            // Append list to tree
            tree.AppendChild(ul);

            // Save to file
            tree.Save(outputPath);

            System.Console.WriteLine("Markdown saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}