// Execute XPath "//svg:path" using Evaluate, count nodes, and write count to pathcount.txt, resolving the svg prefix to http://www.w3.org/2000/svg.

using System;
using System.IO;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class SimpleNsResolver : IXPathNSResolver
{
    public string LookupNamespaceURI(string prefix)
    {
        if (prefix == "svg")
            return "http://www.w3.org/2000/svg";
        return null;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><svg xmlns='http://www.w3.org/2000/svg'><path d='M0,0 L10,10'/></svg></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            IXPathResult result = document.Evaluate(
                "//svg:path",
                document,
                new SimpleNsResolver(),
                XPathResultType.UnorderedNodeIterator,
                null);

            int count = 0;
            Node node;
            while ((node = result.IterateNext()) != null)
            {
                count++;
            }

            File.WriteAllText("pathcount.txt", count.ToString());
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}