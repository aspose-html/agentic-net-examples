// Load HTML, create a blockquote element, set its TextContent, append to body, and save the updated document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><head><title>Sample</title></head><body><p>Original content.</p></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Dom.Element blockquote = document.CreateElement("blockquote");
                Aspose.Html.Dom.Text textNode = document.CreateTextNode("This is a blockquote.");
                blockquote.AppendChild(textNode);
                document.Body.AppendChild(blockquote);
                string outputPath = "output.html";
                document.Save(outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}