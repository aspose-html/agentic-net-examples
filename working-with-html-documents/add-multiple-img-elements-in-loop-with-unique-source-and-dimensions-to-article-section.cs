// Add multiple img elements in a loop, each with unique source and dimensions, to the article section.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Inline HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Image Gallery</title></head><body></body></html>";
            // Load document from string
            var doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the body element
            Aspose.Html.HTMLElement body = doc.Body;

            // Create an <article> element and append to body
            Aspose.Html.HTMLElement article = (Aspose.Html.HTMLElement)doc.CreateElement("article");
            body.AppendChild(article);

            // Add multiple <img> elements in a loop
            for (int i = 1; i <= 5; i++)
            {
                Aspose.Html.Dom.Element element = doc.CreateElement("img");
                Aspose.Html.HTMLImageElement img = (Aspose.Html.HTMLImageElement)element;
                img.Src = $"https://example.com/image{i}.png";
                img.Alt = $"Image {i}";
                img.Width = 100 + i * 10;
                img.Height = 80 + i * 5;

                article.AppendChild(img);
            }

            // Save the modified document
            doc.Save("output.html");
            Console.WriteLine("HTML document saved as output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}