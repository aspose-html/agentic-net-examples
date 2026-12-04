// Load an HTML file, evaluate XPathResultType.Any expression "//article//img[@data-lazy='true']" XPath, collect Src, and save to a text file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string outputPath = "image_srcs.txt";

            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<html><body><article><img data-lazy='true' src='image1.jpg'/><img src='image2.jpg'/><div><img data-lazy='true' src='image3.png'/></div></article></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            File.WriteAllText(outputPath, string.Empty);

            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlPath);

            Aspose.Html.Dom.XPath.IXPathResult result = doc.Evaluate("//article//img[@data-lazy='true']", doc, doc.CreateNSResolver(doc), Aspose.Html.Dom.XPath.XPathResultType.Any, null);

            Aspose.Html.Dom.Node node;
            while ((node = result.IterateNext()) != null)
            {
                Aspose.Html.HTMLImageElement img = (Aspose.Html.HTMLImageElement)node;
                File.AppendAllText(outputPath, img.Src + Environment.NewLine);
            }

            Console.WriteLine("Image sources saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}