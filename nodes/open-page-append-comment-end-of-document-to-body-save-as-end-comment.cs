// Open page.html, append a comment 'End of document' to body, and save end_comment.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "end_comment.html";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            var commentNode = document.CreateComment("End of document");
            document.Body.AppendChild(commentNode);
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}