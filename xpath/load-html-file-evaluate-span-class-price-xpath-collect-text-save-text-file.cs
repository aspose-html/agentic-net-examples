// Load an HTML file, evaluate "//span[@class='price']" XPath, collect text, and save to a text file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><span class='price'>10.99</span><span class='price'>20.00</span><div>Other</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate(
                    "//span[contains(concat(' ', normalize-space(@class), ' '), ' price ')]",
                    document,
                    document.CreateNSResolver(document),
                    Aspose.Html.Dom.XPath.XPathResultType.Any,
                    null);

                var values = new System.Collections.Generic.List<string>();
                Aspose.Html.Dom.Node node;
                while ((node = result.IterateNext()) != null)
                {
                    values.Add(node.TextContent);
                }

                string outputPath = "prices.txt";
                System.IO.File.WriteAllLines(outputPath, values);
                System.Console.WriteLine("Extracted prices saved to " + outputPath);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.Error.WriteLine("Error: " + ex.Message);
        }
    }
}