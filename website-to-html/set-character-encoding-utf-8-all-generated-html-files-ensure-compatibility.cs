// Set character encoding to UTF‑8 for all generated HTML files to ensure compatibility.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><meta charset=\"UTF-8\"><title>Sample</title></head><body><p>Hello, World!</p></body></html>";
                File.WriteAllText(sourcePath, minimalHtml, Encoding.UTF8);
            }

            // Read the HTML content using UTF-8 encoding
            string htmlContent = File.ReadAllText(sourcePath, Encoding.GetEncoding("utf-8"));

            // Load the HTML content into a document (base URI is a placeholder)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Save the document; Aspose.HTML writes files in UTF-8 by default
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}