// Extract text from ".comments p" elements using document.QuerySelectorAll('.comments p') and save to comments_paragraphs.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "comments_paragraphs.txt";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<html><body><div class='comments'><p>First comment</p><p>Second comment</p></div></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var nodeList = document.QuerySelectorAll(".comments p");
            var lines = new System.Collections.Generic.List<string>();

            for (int i = 0; i < nodeList.Length; i++)
            {
                var node = nodeList[i];
                if (node != null)
                {
                    lines.Add(node.TextContent);
                }
            }

            System.IO.File.WriteAllLines(outputPath, lines);
            System.Console.WriteLine("Extracted paragraphs saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}