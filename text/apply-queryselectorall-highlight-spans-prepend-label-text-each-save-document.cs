// Apply QuerySelectorAll for .highlight spans, prepend label text to each, and save the document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><p>Normal text</p><span class=\"highlight\">First</span><div><span class=\"highlight\">Second</span></div></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            Aspose.Html.Collections.NodeList nodes = document.QuerySelectorAll("span.highlight");
            for (int i = 0; i < nodes.Length; i++)
            {
                var element = (Aspose.Html.HTMLElement)nodes[i];
                element.InnerHTML = "Label: " + element.InnerHTML;
            }
            document.Save("output.html");
            Console.WriteLine("Document saved to output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}