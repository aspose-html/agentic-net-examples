// Load an HTML file, evaluate "//img[@alt='logo']" XPath, collect Src attributes, and save to a text file.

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
                string htmlContent = "<!DOCTYPE html><html><body><img alt='logo' src='logo.png'/><img alt='other' src='other.png'/></body></html>";
                System.IO.File.WriteAllText(inputPath, htmlContent);
            }

            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Dom.XPath.IXPathResult result = doc.Evaluate(
                "//img[@alt='logo']",
                doc,
                doc.CreateNSResolver(doc),
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            System.Collections.Generic.List<string> srcList = new System.Collections.Generic.List<string>();
            Aspose.Html.Dom.Node node;
            while ((node = result.IterateNext()) != null)
            {
                Aspose.Html.HTMLImageElement img = (Aspose.Html.HTMLImageElement)node;
                srcList.Add(img.Src);
            }

            string outputPath = "output.txt";
            System.IO.File.WriteAllLines(outputPath, srcList);
            System.Console.WriteLine($"Collected {srcList.Count} image src(s) to {outputPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}