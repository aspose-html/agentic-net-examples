// Use CSS selectors to find all bold text elements and replace their inner HTML with uppercase text.

using System;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><p>This is a <b>bold</b> word and a <strong>strong</strong> word.</p></body></html>";
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("b, strong");
            foreach (HTMLElement element in elements)
            {
                element.InnerHTML = element.InnerHTML.ToUpperInvariant();
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}