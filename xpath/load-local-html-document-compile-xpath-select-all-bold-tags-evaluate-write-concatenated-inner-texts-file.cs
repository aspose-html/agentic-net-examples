// Load a local HTML document, compile an XPath that selects all bold tags, evaluate it, and write the concatenated inner texts to a file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.txt";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><p>Example <b>bold1</b> and <b>bold2</b></p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            using (var document = new Aspose.Html.HTMLDocument(inputPath))
            {
                var expression = document.CreateExpression("//b", null);
                var xpathResult = expression.Evaluate(
                    document.DocumentElement,
                    Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                    null);

                var sb = new System.Text.StringBuilder();
                Aspose.Html.Dom.Node node;
                while ((node = xpathResult.IterateNext()) != null)
                {
                    var element = node as Aspose.Html.Dom.Element;
                    if (element != null)
                    {
                        sb.Append(element.TextContent);
                    }
                }

                System.IO.File.WriteAllText(outputPath, sb.ToString());
            }

            Console.WriteLine("Bold texts concatenated and saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}