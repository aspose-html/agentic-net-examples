// Extract title attributes from all <a> elements using document.GetElementsByTagName('a') and GetAttribute('title'), and save to link_titles.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "link_titles.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <a href=""https://example.com/page1"" title=""First Page"">Link 1</a>
    <a href=""https://example.com/page2"">Link 2 without title</a>
    <a href=""https://example.com/page3"" title=""Third Page"">Link 3</a>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Get all <a> elements
                HTMLCollection links = document.GetElementsByTagName("a");

                // Open the output file for writing
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    // Iterate through the collection and extract title attributes
                    for (int i = 0; i < links.Length; i++)
                    {
                        Element link = (Element)links[i];
                        string title = link.GetAttribute("title");
                        if (!string.IsNullOrEmpty(title))
                        {
                            writer.WriteLine(title);
                        }
                    }
                }
            }

            Console.WriteLine("Title attributes have been extracted to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}