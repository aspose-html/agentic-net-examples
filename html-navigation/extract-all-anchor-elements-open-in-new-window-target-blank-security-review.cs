// Extract all anchor elements that open in a new window (target="_blank") for security review.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = @"
                <html>
                    <head><title>Sample</title></head>
                    <body>
                        <a href=""https://example.com/page1"" target=""_blank"">Link 1</a>
                        <a href=""https://example.com/page2"">Link 2</a>
                        <a href=""https://example.com/page3"" target=""_blank"">Link 3</a>
                    </body>
                </html>";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Collections.HTMLCollection anchors = document.GetElementsByTagName("a");
                for (int i = 0; i < anchors.Length; i++)
                {
                    Aspose.Html.Dom.Element anchor = (Aspose.Html.Dom.Element)anchors[i];
                    string target = anchor.GetAttribute("target");
                    if (string.Equals(target, "_blank", StringComparison.OrdinalIgnoreCase))
                    {
                        string href = anchor.GetAttribute("href");
                        string text = anchor.TextContent != null ? anchor.TextContent.Trim() : string.Empty;
                        Console.WriteLine($"Href: {href}, Text: {text}");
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