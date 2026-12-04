// Load a local HTML file, extract main article text using document.QuerySelector('article'), and save to article.txt.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "article.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><article><h1>Sample Title</h1><p>This is the main article content.</p></article></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            using (var document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Select the first <article> element
                Aspose.Html.Dom.Element articleElement = document.QuerySelector("article");

                // Extract text content
                string articleText = articleElement != null ? articleElement.TextContent : string.Empty;

                // Save the extracted text to a file
                File.WriteAllText(outputPath, articleText);
            }

            Console.WriteLine("Article text extracted and saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}