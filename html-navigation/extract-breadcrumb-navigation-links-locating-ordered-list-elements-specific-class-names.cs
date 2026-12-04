// Extract breadcrumb navigation links by locating ordered list elements with specific class names.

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
                        <nav>
                            <ol class=""breadcrumb"">
                                <li><a href=""/home"">Home</a></li>
                                <li><a href=""/products"">Products</a></li>
                                <li><a href=""/products/widgets"">Widgets</a></li>
                                <li>Current Page</li>
                            </ol>
                        </nav>
                    </body>
                </html>";

            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            var linkElements = document.QuerySelectorAll("ol.breadcrumb a");

            foreach (Aspose.Html.HTMLElement link in linkElements)
            {
                string href = link.GetAttribute("href");
                string text = link.TextContent != null ? link.TextContent.Trim() : string.Empty;
                Console.WriteLine($"{text} -> {href}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}