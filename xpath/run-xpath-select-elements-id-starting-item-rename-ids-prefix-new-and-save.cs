// Run XPath to select elements with id starting 'item', rename ids with prefix 'new_', and save.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<html><body><div id='item1'>First</div><p id='item2'>Second</p><span id='other'>Other</span></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            Aspose.Html.Dom.XPath.IXPathResult xpathResult = document.Evaluate(
                "//*[starts-with(@id,'item')]",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);
            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    string oldId = element.GetAttribute("id");
                    element.SetAttribute("id", "new_" + oldId);
                }
            }
            document.Save("output.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}