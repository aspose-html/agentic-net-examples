// Load source.html, create a comment node 'Generated section' and insert before element with ID 'section1', and save as result15.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "result15.html";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><div id=\"section1\">Original</div></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Dom.Comment comment = document.CreateComment("Generated section");

            Aspose.Html.Dom.Element target = document.GetElementById("section1");
            if (target != null && target.ParentNode != null)
            {
                target.ParentNode.InsertBefore(comment, target);
            }

            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}