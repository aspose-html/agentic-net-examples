// Load an HTML file, evaluate XPathResultType.Any expression "//meta/@content" XPath, collect each content value, and save.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "meta_contents.txt";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><meta name=\"description\" content=\"Sample description\"><meta charset=\"utf-8\" content=\"UTF-8\"><title>Test</title></head><body></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                IXPathResult result = document.Evaluate("//meta/@content", document, document.CreateNSResolver(document), XPathResultType.Any, null);

                List<string> contents = new List<string>();
                Node node;
                while ((node = result.IterateNext()) != null)
                {
                    string value = node.NodeValue != null ? node.NodeValue.ToString() : string.Empty;
                    if (!string.IsNullOrEmpty(value))
                    {
                        contents.Add(value);
                    }
                }

                File.WriteAllLines(outputPath, contents);
            }

            Console.WriteLine("Meta content values saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}