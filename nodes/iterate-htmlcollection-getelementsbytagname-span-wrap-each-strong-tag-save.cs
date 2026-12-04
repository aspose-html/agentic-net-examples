// Iterate over HTMLCollection from GetElementsByTagName('span'), wrap each in a strong tag, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><p>Example <span>text1</span> and <span>text2</span></p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            Aspose.Html.Collections.HTMLCollection spans = document.GetElementsByTagName("span");
            for (int i = 0; i < spans.Length; i++)
            {
                var span = (Aspose.Html.HTMLElement)spans[i];
                var strong = (Aspose.Html.HTMLElement)document.CreateElement("strong");
                strong.InnerHTML = span.InnerHTML;
                span.ParentNode.ReplaceChild(strong, span);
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