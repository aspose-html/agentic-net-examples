// Count the number of <img> nodes using XPath and output the total count.

using System;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string html = @"
                <html>
                    <body>
                        <img src='image1.png' />
                        <div>
                            <img src='image2.jpg' />
                            <p>No image here</p>
                        </div>
                        <img src='image3.gif' />
                    </body>
                </html>";

            // Load HTML from string using two-argument constructor
            HTMLDocument doc = new HTMLDocument(html, "about:blank");

            // Evaluate XPath to select all <img> elements
            IXPathResult result = doc.Evaluate("//img", doc, doc.CreateNSResolver(doc), XPathResultType.Any, null);

            int count = 0;
            Node node;
            while ((node = result.IterateNext()) != null)
            {
                // Cast to HTMLImageElement (optional, not used further)
                HTMLImageElement img = (HTMLImageElement)node;
                count++;
            }

            Console.WriteLine($"Total <img> nodes: {count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}