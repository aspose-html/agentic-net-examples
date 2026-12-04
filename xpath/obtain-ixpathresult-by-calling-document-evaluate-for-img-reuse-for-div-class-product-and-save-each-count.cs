// Obtain an IXPathResult by calling Document.Evaluate for "//img", reuse it for "//div[@class='product']", and save each count.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string htmlContent = "<html><body><img src='a.png'/><img src='b.png'/><div class='product'></div><div class='product'></div></body></html>";
                var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

                // Evaluate XPath for images
                Aspose.Html.Dom.XPath.IXPathResult imgResult = document.Evaluate(
                    "//img",
                    document,
                    document.CreateNSResolver(document),
                    Aspose.Html.Dom.XPath.XPathResultType.Any,
                    null);

                int imgCount = 0;
                Aspose.Html.Dom.Node node;
                while ((node = imgResult.IterateNext()) != null)
                {
                    imgCount++;
                }
                System.Console.WriteLine($"Image count: {imgCount}");

                // Evaluate XPath for product divs
                Aspose.Html.Dom.XPath.IXPathResult divResult = document.Evaluate(
                    "//div[@class='product']",
                    document,
                    document.CreateNSResolver(document),
                    Aspose.Html.Dom.XPath.XPathResultType.Any,
                    null);

                int divCount = 0;
                while ((node = divResult.IterateNext()) != null)
                {
                    divCount++;
                }
                System.Console.WriteLine($"Product div count: {divCount}");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}