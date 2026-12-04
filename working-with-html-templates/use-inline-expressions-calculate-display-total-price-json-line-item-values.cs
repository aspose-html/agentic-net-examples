// Use inline expressions to calculate and display total price from JSON line item values.

using System;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<html><body>" +
                                 "<span class='price'>12.99</span>" +
                                 "<span class='price'>5.50</span>" +
                                 "<span class='price'>7.25</span>" +
                                 "</body></html>";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate(
                    "//span[contains(concat(' ', normalize-space(@class), ' '), ' price ')]",
                    document,
                    document.CreateNSResolver(document),
                    Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                    null);

                double sum = 0;
                Aspose.Html.Dom.Node node;
                while ((node = result.IterateNext()) != null)
                {
                    if (double.TryParse(node.TextContent, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                    {
                        sum += value;
                    }
                }

                Console.WriteLine($"Total price: {sum.ToString(CultureInfo.InvariantCulture)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}