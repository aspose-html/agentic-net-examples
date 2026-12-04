// Open page.html, replace body innerHTML with an article containing a heading, and save body_article.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "body_article.html";

            // Create a minimal input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Original content</p></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath);

            // Replace body innerHTML with an article containing a heading
            Aspose.Html.HTMLElement body = doc.Body;
            body.InnerHTML = "<article><h1>Sample Heading</h1></article>";

            // Save the modified document
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}