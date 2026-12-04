// Traverse DOM with TreeWalker using a comment-node filter and write each comment text to comments.txt.

using System;
using System.IO;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Dom.Traversal.Filters;

class CommentNodeFilter : NodeFilter
{
    public override short AcceptNode(Node n)
    {
        return n.NodeName == "#comment" ? FILTER_ACCEPT : FILTER_SKIP;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "comments.txt";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<!--First comment--><html><body><!--Second comment--><p>Text</p><!--Third comment--></body></html>");
            }

            // Ensure output file is empty
            File.WriteAllText(outputPath, string.Empty);

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var walker = document.CreateTreeWalker(
                document.DocumentElement,
                NodeFilter.SHOW_ALL,
                new CommentNodeFilter());

            Node node;
            while ((node = walker.NextNode()) != null)
            {
                string comment = node.NodeValue;
                File.AppendAllText(outputPath, comment + Environment.NewLine);
            }

            Console.WriteLine("Comments have been extracted to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}