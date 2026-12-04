// Load page.html, insert a comment 'Content start' before element id 'content', and save comment_before_content.html.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "comment_before_content.html";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Dom.Element contentElement = document.GetElementById("content");
            if (contentElement != null)
            {
                Aspose.Html.Dom.Comment commentNode = document.CreateComment("Content start");
                Aspose.Html.Dom.Node parentNode = contentElement.ParentNode;
                parentNode.InsertBefore(commentNode, contentElement);
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}