// Load an HTML file, evaluate "//div[contains(@class,'featured')]" XPath, collect inner text, and save.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "output.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body>" +
                                    "<div class='featured'>Featured Content 1</div>" +
                                    "<div class='other'>Other Content</div>" +
                                    "<div class='featured'>Featured Content 2</div>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Evaluate XPath to select divs with class containing 'featured'
                string xpath = "//div[contains(@class,'featured')]";
                Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate(
                    xpath,
                    document,
                    null,
                    Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                    null);

                // Collect inner HTML of each matched element
                List<string> collectedTexts = new List<string>();
                Aspose.Html.Dom.Node node;
                while ((node = result.IterateNext()) != null)
                {
                    if (node is Aspose.Html.HTMLElement element)
                    {
                        collectedTexts.Add(element.InnerHTML);
                    }
                }

                // Save the collected texts to a file
                File.WriteAllLines(outputPath, collectedTexts);
            }

            Console.WriteLine("Extraction completed. Results saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}