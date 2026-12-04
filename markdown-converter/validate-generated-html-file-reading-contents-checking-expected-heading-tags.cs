// Validate the generated HTML file by reading its contents and checking for expected heading tags.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Main Title</h1><h2>Sub Title</h2><p>Sample paragraph.</p></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Retrieve heading elements
            HTMLCollection h1Elements = document.GetElementsByTagName("h1");
            HTMLCollection h2Elements = document.GetElementsByTagName("h2");

            bool hasH1 = h1Elements.Length > 0;
            bool hasH2 = h2Elements.Length > 0;

            Console.WriteLine($"Validation result: H1 present = {hasH1}, H2 present = {hasH2}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}