// Extract image URLs using XPath "//img/@src" and write them to a text file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body>" +
                                 "<img src='image1.jpg'/>" +
                                 "<img src=\"https://example.com/img2.png\"/>" +
                                 "</body></html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Evaluate XPath to select all <img> elements
            var xpathResult = document.Evaluate(
                "//img",
                document,
                document.CreateNSResolver(document),
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            // Prepare output file
            const string outputPath = "image_urls.txt";
            using (var writer = new StreamWriter(outputPath))
            {
                Aspose.Html.Dom.Node node;
                while ((node = xpathResult.IterateNext()) != null)
                {
                    var img = (Aspose.Html.HTMLImageElement)node;
                    writer.WriteLine(img.Src);
                }
            }

            Console.WriteLine($"Image URLs have been written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}