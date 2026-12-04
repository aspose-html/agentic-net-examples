// Remove img elements from a supplied local HTML DOM and convert the remaining HTML to Markdown.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string markdownPath = "output.md";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<html><body><h1>Sample Title</h1><p>Some text here.</p><img src='image.png' alt='sample image'/></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document from the local file
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
            {
                // Remove all <img> elements from the DOM
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
                for (int i = images.Length - 1; i >= 0; i--)
                {
                    Aspose.Html.Dom.Element img = images[i] as Aspose.Html.Dom.Element;
                    if (img != null && img.ParentNode != null)
                    {
                        img.ParentNode.RemoveChild(img);
                    }
                }

                // Convert the modified HTML to Markdown
                Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(document, mdOptions, markdownPath);

                Console.WriteLine($"Markdown file created at: {Path.GetFullPath(markdownPath)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}