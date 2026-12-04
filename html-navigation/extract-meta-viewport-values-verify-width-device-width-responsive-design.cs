// Extract all meta viewport values and verify they contain width=device‑width for responsive design.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with meta viewport tags
            string htmlContent = @"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta name=""viewport"" content=""width=device-width, initial-scale=1"">
                    <meta name=""viewport"" content=""initial-scale=1"">
                    <meta charset=""UTF-8"">
                </head>
                <body>
                    <h1>Sample Page</h1>
                </body>
                </html>";

            // Load HTML document from inline content
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Get all <meta> elements
                Aspose.Html.Collections.HTMLCollection metaElements = document.GetElementsByTagName("meta");

                bool anyViewportFound = false;
                for (int i = 0; i < metaElements.Length; i++)
                {
                    Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)metaElements[i];
                    string nameAttr = element.GetAttribute("name");
                    if (!string.IsNullOrEmpty(nameAttr) && nameAttr.Equals("viewport", StringComparison.OrdinalIgnoreCase))
                    {
                        anyViewportFound = true;
                        string contentAttr = element.GetAttribute("content") ?? string.Empty;
                        bool containsWidth = contentAttr.IndexOf("width=device-width", StringComparison.OrdinalIgnoreCase) >= 0;
                        Console.WriteLine($"Meta viewport content: \"{contentAttr}\"");
                        Console.WriteLine(containsWidth
                            ? "✅ Contains width=device-width."
                            : "❌ Does NOT contain width=device-width.");
                    }
                }

                if (!anyViewportFound)
                {
                    Console.WriteLine("No meta viewport tags were found in the document.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}