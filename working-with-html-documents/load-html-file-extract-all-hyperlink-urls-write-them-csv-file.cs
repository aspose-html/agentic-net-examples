// Load an HTML file, extract all hyperlink URLs, and write them to a CSV file.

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
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "links.csv";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <a href=""https://example.com"">Example</a>
    <a href=""https://openai.com"">OpenAI</a>
    <a href=""page2.html"">Relative Link</a>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Get all anchor elements
                HTMLCollection linkCollection = document.GetElementsByTagName("a");

                // Prepare CSV writer
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    // Write CSV header
                    writer.WriteLine("Url");

                    // Iterate over links and write href values
                    for (int i = 0; i < linkCollection.Length; i++)
                    {
                        Element linkElement = linkCollection[i] as Element;
                        if (linkElement != null)
                        {
                            string href = linkElement.GetAttribute("href");
                            if (!string.IsNullOrEmpty(href))
                            {
                                writer.WriteLine(href);
                            }
                        }
                    }
                }
            }

            Console.WriteLine("Hyperlink URLs have been extracted to '" + outputPath + "'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}