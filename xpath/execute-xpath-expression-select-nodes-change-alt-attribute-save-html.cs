// Execute an XPath expression to select nodes, change their alt attribute, and save the HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with images
            string htmlContent = @"
                <html>
                    <body>
                        <img src='image1.png' />
                        <img src='image2.jpg' alt='Existing Alt' />
                        <img src='image3.gif' alt='' />
                    </body>
                </html>";

            // Load HTML document from string (use two-argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Evaluate XPath to select all <img> elements
            Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate(
                "//img",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            // Iterate over selected nodes and set missing/empty alt attributes
            Aspose.Html.Dom.Node node;
            while ((node = result.IterateNext()) != null)
            {
                var element = node as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    var img = element as Aspose.Html.HTMLImageElement;
                    if (img != null)
                    {
                        string alt = img.GetAttribute("alt");
                        if (string.IsNullOrWhiteSpace(alt))
                        {
                            img.SetAttribute("alt", "AutoAlt");
                        }
                    }
                }
            }

            // Save the modified HTML to a file
            document.Save("output.html");
            Console.WriteLine("HTML saved to output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}