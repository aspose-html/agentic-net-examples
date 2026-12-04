// Select all anchor elements with href ending in ".pdf" using CSS selector and log URLs.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body>" +
                                 "<a href='doc1.pdf'>PDF 1</a>" +
                                 "<a href='http://example.com/file.pdf'>PDF 2</a>" +
                                 "<a href='image.png'>Image</a>" +
                                 "</body></html>";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Collections.NodeList nodes = document.QuerySelectorAll("a[href$='.pdf']");

                foreach (Aspose.Html.Dom.Node node in nodes)
                {
                    Aspose.Html.HTMLElement anchor = node as Aspose.Html.HTMLElement;
                    if (anchor != null)
                    {
                        string href = anchor.GetAttribute("href");
                        Console.WriteLine(href);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}