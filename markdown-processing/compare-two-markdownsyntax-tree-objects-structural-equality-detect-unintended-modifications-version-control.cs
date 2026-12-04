// Compare two MarkdownSyntaxTree objects for structural equality to detect unintended modifications during version control.

using System;
using System.Reflection;
using Aspose.Html.Toolkit.Markdown.Syntax;

class Program
{
    static void Main()
    {
        try
        {
            // Create first MarkdownSyntaxTree
            MarkdownSyntaxTree tree1 = new MarkdownSyntaxTree();
            MarkdownSyntaxNode paragraph1 = tree1.SyntaxFactory.Paragraph();
            MarkdownSyntaxNode text1 = tree1.SyntaxFactory.Text("Hello World");
            paragraph1.AppendChild(text1);
            tree1.AppendChild(paragraph1);

            // Create second MarkdownSyntaxTree
            MarkdownSyntaxTree tree2 = new MarkdownSyntaxTree();
            MarkdownSyntaxNode paragraph2 = tree2.SyntaxFactory.Paragraph();
            MarkdownSyntaxNode text2 = tree2.SyntaxFactory.Text("Hello World");
            paragraph2.AppendChild(text2);
            tree2.AppendChild(paragraph2);

            // Compare the two trees
            bool areEqual = AreNodesEqual(tree1, tree2);
            Console.WriteLine("MarkdownSyntaxTree structural equality: " + areEqual);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static bool AreNodesEqual(MarkdownSyntaxNode node1, MarkdownSyntaxNode node2)
    {
        if (node1 == null && node2 == null)
            return true;
        if (node1 == null || node2 == null)
            return false;
        if (node1.GetType() != node2.GetType())
            return false;

        // Compare leaf node values if applicable
        Type nodeType = node1.GetType();
        if (nodeType.FullName == "Aspose.Html.Toolkit.Markdown.Syntax.TextSyntaxNode")
        {
            PropertyInfo valueProp = nodeType.GetProperty("Value", BindingFlags.Public | BindingFlags.Instance);
            if (valueProp != null)
            {
                string val1 = (string)valueProp.GetValue(node1);
                string val2 = (string)valueProp.GetValue(node2);
                if (val1 != val2)
                    return false;
            }
        }

        // Compare children recursively
        MarkdownSyntaxNode child1 = node1.FirstChild;
        MarkdownSyntaxNode child2 = node2.FirstChild;
        while (child1 != null && child2 != null)
        {
            if (!AreNodesEqual(child1, child2))
                return false;
            child1 = child1.NextSibling;
            child2 = child2.NextSibling;
        }

        // If one has extra children
        if (child1 != null || child2 != null)
            return false;

        return true;
    }
}