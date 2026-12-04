// Detect and list all elements with tabindex attributes to evaluate keyboard navigation order.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><body>" +
                          "<a href=\"#\" tabindex=\"1\">Link1</a>" +
                          "<button tabindex=\"2\">Button</button>" +
                          "<div>Div without tabindex</div>" +
                          "<input type=\"text\" tabindex=\"3\"/>" +
                          "</body></html>";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank"))
            {
                Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("[tabindex]");
                for (int i = 0; i < elements.Length; i++)
                {
                    Aspose.Html.HTMLElement element = elements[i] as Aspose.Html.HTMLElement;
                    if (element != null)
                    {
                        string tagName = element.TagName;
                        string tabindex = element.GetAttribute("tabindex");
                        string text = element.TextContent != null ? element.TextContent.Trim() : string.Empty;
                        Console.WriteLine($"Tag: {tagName}, TabIndex: {tabindex}, Text: {text}");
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