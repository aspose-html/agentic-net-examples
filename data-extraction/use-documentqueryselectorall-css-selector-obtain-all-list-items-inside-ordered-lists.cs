// Use Document.QuerySelectorAll with a CSS selector to obtain all list items inside ordered lists.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = @"
                <html>
                    <body>
                        <ol>
                            <li>First item</li>
                            <li>Second item</li>
                        </ol>
                        <ul>
                            <li>Unordered item</li>
                        </ul>
                        <ol>
                            <li>Third item</li>
                        </ol>
                    </body>
                </html>";

            // Load HTML content with a base URI
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Select all <li> elements that are inside <ol> elements
            var elements = document.QuerySelectorAll("ol li");

            for (int i = 0; i < elements.Length; i++)
            {
                var element = elements[i] as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    Console.WriteLine(element.InnerHTML);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}