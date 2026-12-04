// Use XPath to find images lacking alt attribute, assign default alt text, and save changes.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output file paths
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><img src=\"image1.png\"><img src=\"image2.png\" alt=\"Existing alt\"><img src=\"image3.png\"></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Use XPath to select <img> elements without an alt attribute
            var xpathResult = document.Evaluate(
                "//img[not(@alt)]",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                var img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    img.SetAttribute("alt", "default alt text");
                }
            }

            // Save the modified document
            document.Save(outputPath);
            System.Console.WriteLine("Processing completed. Output saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}