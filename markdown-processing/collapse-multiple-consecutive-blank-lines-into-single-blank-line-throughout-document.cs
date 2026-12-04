// Collapse multiple consecutive blank lines into a single blank line throughout the document.

using System;
using System.IO;
using System.Text.RegularExpressions;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html>\n<html>\n<head>\n<title>Sample</title>\n</head>\n<body>\n<h1>Hello World</h1>\n\n\n<p>This is a paragraph.</p>\n\n\n\n<p>Another paragraph.</p>\n</body>\n</html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            string html = document.DocumentElement.OuterHTML;
            string collapsedHtml = Regex.Replace(html, @"(\r?\n){2,}", "\n");
            string outputPath = "output.html";
            File.WriteAllText(outputPath, collapsedHtml);
            Console.WriteLine($"HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}