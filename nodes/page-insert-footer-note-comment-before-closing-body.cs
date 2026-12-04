// Open page.html, insert a comment 'Footer note' before closing body tag, and save footer_comment.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            string outputPath = "footer_comment.html";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.HTMLElement body = document.Body;
                var commentNode = document.CreateComment("Footer note");
                body.AppendChild(commentNode);
                document.Save(outputPath);
            }

            Console.WriteLine("Comment inserted and saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}