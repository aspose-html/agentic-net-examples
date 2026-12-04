// Find images with src attributes via XPath and write each src to image_sources.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<html><body>" +
                                    "<img src=\"image1.png\"/>" +
                                    "<p>Sample text</p>" +
                                    "<img src=\"https://example.com/image2.jpg\"/>" +
                                    "</body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlPath);

            Aspose.Html.Dom.XPath.IXPathResult result = doc.Evaluate(
                "//img",
                doc,
                doc.CreateNSResolver(doc),
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            var srcList = new System.Collections.Generic.List<string>();
            Aspose.Html.Dom.Node node;
            while ((node = result.IterateNext()) != null)
            {
                Aspose.Html.HTMLImageElement img = (Aspose.Html.HTMLImageElement)node;
                srcList.Add(img.Src);
            }

            string outputPath = "image_sources.txt";
            System.IO.File.WriteAllLines(outputPath, srcList);
            Console.WriteLine($"Found {srcList.Count} image src(s). Written to {outputPath}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}