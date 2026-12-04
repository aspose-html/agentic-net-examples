// Load page.html, insert a comment 'Content end' after element id 'content', and save content_end_comment.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "content_end_comment.html";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Dom.Element contentElement = document.GetElementById("content");
            if (contentElement != null)
            {
                Aspose.Html.Dom.Comment commentNode = document.CreateComment("Content end");
                Aspose.Html.Dom.Node parentNode = contentElement.ParentNode;
                parentNode.InsertBefore(commentNode, contentElement.NextSibling);
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}