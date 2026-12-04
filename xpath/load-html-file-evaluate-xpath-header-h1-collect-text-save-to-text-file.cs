// Load an HTML file, evaluate XPathResultType.Any expression "//header//h1" XPath, collect text, and save to a text file.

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
                System.IO.File.WriteAllText(inputPath,
                    "<html><body><header><h1>Title 1</h1><h1>Title 2</h1></header></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate(
                "//header//h1",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            Aspose.Html.Dom.Node node = result.IterateNext();
            while (node != null)
            {
                sb.AppendLine(node.TextContent);
                node = result.IterateNext();
            }

            System.IO.File.WriteAllText(outputPath, sb.ToString());

            System.Console.WriteLine("Extracted text saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}