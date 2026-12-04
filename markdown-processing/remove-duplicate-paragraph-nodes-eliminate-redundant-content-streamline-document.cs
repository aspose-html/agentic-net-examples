// Remove duplicate paragraph nodes to eliminate redundant content and streamline the document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><p>First</p><p>Second</p><p>First</p><p>Third</p><p>Second</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var paragraphs = document.GetElementsByTagName("p");
            var seen = new System.Collections.Generic.HashSet<string>();

            for (int i = paragraphs.Length - 1; i >= 0; i--)
            {
                var p = (Aspose.Html.HTMLParagraphElement)paragraphs[i];
                string text = p.TextContent;
                if (!seen.Add(text))
                {
                    var parent = p.ParentNode;
                    parent.RemoveChild(p);
                }
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("Duplicate paragraphs removed. Saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}