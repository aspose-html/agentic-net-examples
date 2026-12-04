// Open article.html, insert a comment 'Section start' before first h2, and save commented.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "article.html";
            string outputPath = "commented.html";

            var document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Collections.HTMLCollection h2Elements = document.GetElementsByTagName("h2");
            if (h2Elements.Length > 0)
            {
                Aspose.Html.Dom.Node firstH2 = h2Elements[0];
                Aspose.Html.Dom.Comment commentNode = document.CreateComment("Section start");
                firstH2.ParentNode.InsertBefore(commentNode, firstH2);
            }

            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}