// Create a function that accepts a CSS selector and returns the inner text of the first matching element.

using System;

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string html = "<html><body><p id='p1'>Hello <b>World</b></p><div class='test'>Sample</div></body></html>";
                string selector = "#p1";
                string result = GetInnerText(html, selector);
                Console.WriteLine($"Inner text of selector '{selector}': {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static string GetInnerText(string htmlContent, string cssSelector)
        {
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var element = document.QuerySelector(cssSelector) as Aspose.Html.HTMLElement;
            if (element != null)
            {
                return element.InnerHTML;
            }
            return string.Empty;
        }
    }
}