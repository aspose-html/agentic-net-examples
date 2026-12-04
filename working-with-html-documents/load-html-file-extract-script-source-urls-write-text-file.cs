// Load an HTML file, extract all script source URLs, and write them to a text file.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "script_urls.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <script src=""https://example.com/script1.js""></script>
    <script src=""/local/script2.js""></script>
    <script>console.log('inline script');</script>
</head>
<body>
    <h1>Sample</h1>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <script> elements
            Aspose.Html.Collections.HTMLCollection scriptElements = document.GetElementsByTagName("script");

            // Collect script src URLs
            List<string> srcUrls = new List<string>();
            for (int i = 0; i < scriptElements.Length; i++)
            {
                Aspose.Html.Dom.Element scriptElement = (Aspose.Html.Dom.Element)scriptElements[i];
                string src = scriptElement.GetAttribute("src");
                if (!string.IsNullOrEmpty(src))
                {
                    srcUrls.Add(src);
                    Console.WriteLine(src);
                }
            }

            // Write the URLs to the output text file
            File.WriteAllLines(outputPath, srcUrls);
            Console.WriteLine($"Script URLs have been written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}