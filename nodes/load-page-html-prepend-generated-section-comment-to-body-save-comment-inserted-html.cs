// Load page.html, prepend a comment 'Generated section' to body, and save comment_inserted.html.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "comment_inserted.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.HTMLElement body = document.Body;
                Aspose.Html.Dom.Comment commentNode = document.CreateComment("Generated section");
                Aspose.Html.Dom.Node firstChild = body.FirstChild;
                body.InsertBefore(commentNode, firstChild);
                document.Save(outputPath);
            }

            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}