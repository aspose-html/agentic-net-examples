// Load an HTML file, evaluate "//form[@id='search']//input[@type='text']/@name" XPath, collect name attributes, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputHtmlPath = "output.html";
            string outputTxtPath = "names.txt";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><form id='search'><input type='text' name='query1'/><input type='text' name='query2'/></form></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                var xpathResult = document.Evaluate("//form[@id='search']//input[@type='text']/@name", document, null, Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator, null);
                var names = new System.Collections.Generic.List<string>();
                Aspose.Html.Dom.Node node;
                while ((node = xpathResult.IterateNext()) != null)
                {
                    var attr = node as Aspose.Html.Dom.Attr;
                    if (attr != null)
                    {
                        names.Add(attr.Value);
                    }
                }

                document.Save(outputHtmlPath);
                System.IO.File.WriteAllLines(outputTxtPath, names);
            }

            Console.WriteLine("Processing completed.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}