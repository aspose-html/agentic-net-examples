// Create a style element containing .highlighted { border: 2px solid red; }, append to head, save.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<html><head></head><body></body></html>";
            string baseUri = "about:blank";
            string outputPath = "output.html";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = ".highlighted { border: 2px solid red; }";

            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)headCollection[0];
            head.AppendChild(style);

            document.Save(outputPath);
            System.Console.WriteLine("HTML document saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}