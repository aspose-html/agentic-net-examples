// Load an HTML file, evaluate "//img[position()=last()]" XPath, collect Src of last image, and save.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "lastImageSrc.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src=""image1.png"" />
    <img src=""image2.jpg"" />
    <img src=""image3.gif"" />
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to get the last <img> element
            Aspose.Html.Dom.XPath.IXPathResult result = doc.Evaluate(
                "//img[position()=last()]",
                doc,
                doc.CreateNSResolver(doc),
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            // Retrieve the node
            Aspose.Html.Dom.Node node = result.IterateNext();

            if (node != null)
            {
                Aspose.Html.HTMLImageElement img = (Aspose.Html.HTMLImageElement)node;
                string src = img.Src;

                // Output the src value
                Console.WriteLine("Last image src: " + src);

                // Save the src to a text file
                File.WriteAllText(outputPath, src);
                Console.WriteLine("Src saved to: " + outputPath);
            }
            else
            {
                Console.WriteLine("No <img> elements found in the document.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}