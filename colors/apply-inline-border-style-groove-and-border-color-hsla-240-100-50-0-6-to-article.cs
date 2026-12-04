// Load article_border_hsla.html, apply inline border-style groove and border-color hsla(240,100%,50%,0.6) to <article>, save article_border_hsla.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "article_border_hsla.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><article>Content</article></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <article> element
            var articles = document.GetElementsByTagName("article");
            if (articles.Length > 0)
            {
                var article = articles[0] as Aspose.Html.HTMLElement;
                if (article != null)
                {
                    article.Style.BorderStyle = "groove";
                    article.Style.BorderColor = "hsla(240,100%,50%,0.6)";
                }
            }

            // Save the modified document back to the same file
            document.Save(inputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}