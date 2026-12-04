// Load an HTML file, evaluate XPathResultType.Any expression "//script" XPath, count nodes, and save count to a text file.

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
                string sampleContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><script src='a.js'></script><script>console.log('test');</script></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleContent);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate("//script", document, null, Aspose.Html.Dom.XPath.XPathResultType.Any, null);
            int count = 0;
            Aspose.Html.Dom.Node node;
            while ((node = result.IterateNext()) != null)
            {
                count++;
            }

            string outputPath = "scriptCount.txt";
            System.IO.File.WriteAllText(outputPath, count.ToString());

            System.Console.WriteLine("Script nodes count: " + count);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}