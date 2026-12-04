// Load a local HTML document, select the first element matching '.highlight' with QuerySelector and save its inner HTML to a text file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Ensure sample HTML file exists
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleContent = "<html><body><p class='highlight'>Highlighted text</p><p>Other text</p></body></html>";
                File.WriteAllText(htmlPath, sampleContent);
            }

            // Load HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Select first element with class 'highlight'
            Aspose.Html.Dom.Element element = document.QuerySelector(".highlight");
            if (element == null)
            {
                Console.WriteLine("No element with class 'highlight' found.");
                return;
            }

            // Cast to HTMLElement to access InnerHTML
            var htmlElement = element as Aspose.Html.HTMLElement;
            if (htmlElement == null)
            {
                Console.WriteLine("Selected element is not an HTMLElement.");
                return;
            }

            string innerHtml = htmlElement.InnerHTML;

            // Save inner HTML to text file
            string outputPath = "highlight.txt";
            File.WriteAllText(outputPath, innerHtml);

            Console.WriteLine($"Inner HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}