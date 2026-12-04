// Load an HTML file, evaluate "//img[@width>200]" XPath, collect Src of wide images, and save.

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
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "wide-images.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body>" +
                                    "<img src=\"image1.jpg\" width=\"250\" />" +
                                    "<img src=\"image2.png\" width=\"150\" />" +
                                    "<img src=\"image3.gif\" width=\"300\" />" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument doc = new HTMLDocument(inputPath);

            // Evaluate XPath to find images with width > 200
            IXPathResult result = doc.Evaluate(
                "//img[@width>200]",
                doc,
                doc.CreateNSResolver(doc),
                XPathResultType.Any,
                null);

            // Collect src attributes of matching images
            List<string> srcList = new List<string>();
            Node node;
            while ((node = result.IterateNext()) != null)
            {
                HTMLImageElement img = (HTMLImageElement)node;
                srcList.Add(img.Src);
                Console.WriteLine(img.Src);
            }

            // Save the collected src values to a text file
            File.WriteAllLines(outputPath, srcList);
            Console.WriteLine("Saved list of wide image sources to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}