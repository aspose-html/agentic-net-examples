// Use HtmlLoadOptions to specify the correct encoding when loading non-UTF-8 HTML pages.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string sourcePath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file with a non‑UTF‑8 encoding if it does not exist
            if (!File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><meta charset=\"windows-1252\"></head><body>Sample text with special character: €</body></html>";
                File.WriteAllText(sourcePath, sampleHtml, Encoding.GetEncoding("windows-1252"));
            }

            // Load the HTML content using the correct encoding
            string htmlContent = File.ReadAllText(sourcePath, Encoding.GetEncoding("windows-1252"));

            // Create an HTMLDocument from the raw content (two‑argument constructor)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Save the document to the output path
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}