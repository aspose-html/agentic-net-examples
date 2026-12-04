// Load an HTML file, change the first article's text color to #FF6347 via inline CSS, and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><body><article>Sample text</article></body></html>");
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <article> element and change its text color
            Aspose.Html.Collections.HTMLCollection articles = document.GetElementsByTagName("article");
            if (articles.Length > 0)
            {
                var firstArticle = (Aspose.Html.HTMLElement)articles[0];
                firstArticle.Style.Color = "#FF6347";
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}