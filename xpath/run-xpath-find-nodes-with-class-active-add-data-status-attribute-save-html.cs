// Run XPath to find nodes with class 'active', add data-status attribute, and save the HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><div class='active'>Item1</div><p class='inactive'>Item2</p><span class='active'>Item3</span></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            string xpathExpression = "//*[contains(concat(' ', normalize-space(@class), ' '), ' active ')]";
            Aspose.Html.Dom.XPath.IXPathResult xpathResult = document.Evaluate(
                xpathExpression,
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            for (Aspose.Html.Dom.Node node; (node = xpathResult.IterateNext()) != null;)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.SetAttribute("data-status", "true");
                }
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}