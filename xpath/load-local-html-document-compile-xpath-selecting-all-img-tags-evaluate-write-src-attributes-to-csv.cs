// Load a local HTML document, compile an XPath selecting all img tags, evaluate it, and write the src attributes to a CSV file.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input and output paths
            string htmlPath = "sample.html";
            string csvPath = "images.csv";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src=""image1.png"" alt=""Image 1"" />
    <p>Some text here.</p>
    <img src=""https://example.com/image2.jpg"" alt=""Image 2"" />
</body>
</html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlPath);

            // Compile and evaluate XPath to select all <img> elements
            Aspose.Html.Dom.XPath.IXPathResult result = doc.Evaluate(
                "//img",
                doc,
                doc.CreateNSResolver(doc),
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            // Open CSV writer
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(csvPath, false))
            {
                // Write CSV header
                writer.WriteLine("src");

                // Iterate over result nodes and write src attributes
                Aspose.Html.Dom.Node node;
                while ((node = result.IterateNext()) != null)
                {
                    Aspose.Html.HTMLImageElement img = (Aspose.Html.HTMLImageElement)node;
                    string src = img.Src;
                    writer.WriteLine(src);
                }
            }

            System.Console.WriteLine("Image sources have been written to: " + csvPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}