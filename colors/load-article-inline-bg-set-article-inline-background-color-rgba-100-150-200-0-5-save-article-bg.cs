// Load article_inline_bg.html, set <article> inline background-color rgba(100,150,200,0.5), save article_bg.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "article_inline_bg.html";
            string outputPath = "article_bg.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><article>Content</article></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <article> element and set its inline background color
            var articles = document.GetElementsByTagName("article");
            if (articles.Length > 0)
            {
                var article = articles[0] as Aspose.Html.HTMLElement;
                if (article != null)
                {
                    article.Style.BackgroundColor = "rgba(100,150,200,0.5)";
                }
            }

            // Save the modified document
            document.Save(outputPath);

            System.Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}