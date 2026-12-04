// Load an HTML file and extract image source attributes by selecting img tags with a CSS selector.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define a sample HTML file path
            string htmlFilePath = "sample.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlFilePath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src=""image1.png"" alt=""Image 1"" />
    <p>Some text here.</p>
    <img src=""https://example.com/image2.jpg"" />
</body>
</html>";
                File.WriteAllText(htmlFilePath, sampleHtml);
            }

            // Load the HTML document from the file
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlFilePath))
            {
                // Select all <img> elements using a CSS selector
                Aspose.Html.Collections.NodeList imgNodes = document.QuerySelectorAll("img");

                // Iterate over the selected nodes and extract the src attribute
                foreach (Node node in imgNodes)
                {
                    Aspose.Html.HTMLImageElement imgElement = node as Aspose.Html.HTMLImageElement;
                    if (imgElement != null)
                    {
                        string src = imgElement.Src;
                        Console.WriteLine(src);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}