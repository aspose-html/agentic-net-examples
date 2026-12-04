// Load an HTML file, normalize whitespace inside text nodes, and write the cleaned document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<html><body><p>   This   is   a   test.\nNew line   </p></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            NormalizeWhitespace(document.DocumentElement);
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }

    static void NormalizeWhitespace(Aspose.Html.Dom.Node node)
    {
        var child = node.FirstChild;
        while (child != null)
        {
            var next = child.NextSibling;
            if (child.NodeName == "#text")
            {
                string txt = child.TextContent;
                string normalized = System.Text.RegularExpressions.Regex.Replace(txt, @"\s+", " ").Trim();
                child.TextContent = normalized;
            }
            else
            {
                NormalizeWhitespace(child);
            }
            child = next;
        }
    }
}