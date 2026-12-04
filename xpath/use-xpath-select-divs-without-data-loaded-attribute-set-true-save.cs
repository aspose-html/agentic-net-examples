// Use XPath to select divs without data-loaded attribute, set it to true, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><div id='first'></div><div id='second' data-loaded='false'></div></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var xpathResult = document.Evaluate(
                "//div[not(@data-loaded)]",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                var element = (Aspose.Html.Dom.Element)node;
                element.SetAttribute("data-loaded", "true");
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            System.Console.WriteLine("Modified document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}