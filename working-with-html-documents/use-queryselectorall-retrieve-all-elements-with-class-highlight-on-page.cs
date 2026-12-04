// Use QuerySelectorAll to retrieve all elements with class "highlight" on the page.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body>" +
                          "<p class='highlight'>First highlighted paragraph.</p>" +
                          "<div class='highlight'>Second highlighted div.</div>" +
                          "<span>Regular span.</span>" +
                          "</body></html>";

            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".highlight");

            foreach (Aspose.Html.HTMLElement element in elements)
            {
                Console.WriteLine(element.InnerHTML);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}