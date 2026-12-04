// Use HtmlDocument.QuerySelectorAll with CSS selector "img[data-important='true']" to target specific images.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body>" +
                          "<img src='a.jpg' data-important='true'/>" +
                          "<img src='b.jpg'/>" +
                          "<img src='c.png' data-important='true'/>" +
                          "</body></html>";

            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var importantImages = document.QuerySelectorAll("img[data-important='true']");

            System.Console.WriteLine($"Found {importantImages.Length} important image(s).");

            foreach (Aspose.Html.Dom.Node node in importantImages)
            {
                var element = node as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    string src = element.GetAttribute("src");
                    System.Console.WriteLine($"Image src: {src}");
                }
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}