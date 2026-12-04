// Configure the parser to ignore XML namespaces when navigating HTML documents containing mixed content.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html xmlns:ns=\"http://example.com\"><body><ns:custom>Value</ns:custom></body></html>";
            // Load inline HTML content. Aspose.Html does not expose a parser setting to ignore XML namespaces.
            // Navigation can be performed using tag names without namespace prefixes.
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            Aspose.Html.Collections.HTMLCollection elements = document.GetElementsByTagName("custom");
            for (int i = 0; i < elements.Length; i++)
            {
                Aspose.Html.Dom.Element element = (Aspose.Html.Dom.Element)elements[i];
                Console.WriteLine(element.TagName);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}