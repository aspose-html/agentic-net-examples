// Extract footer paragraph text from "footer p" using document.QuerySelectorAll('footer p') and save to footer_paragraphs.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with footer paragraphs
            string htmlContent = "<html><body><footer><p>First paragraph.</p><p>Second paragraph.</p></footer></body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all <p> elements inside <footer>
            Aspose.Html.Collections.NodeList paragraphs = document.QuerySelectorAll("footer p");

            var lines = new System.Collections.Generic.List<string>();

            for (int i = 0; i < paragraphs.Length; i++)
            {
                var element = paragraphs[i] as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    lines.Add(element.TextContent);
                }
            }

            // Save extracted texts to a file
            string outputPath = "footer_paragraphs.txt";
            System.IO.File.WriteAllLines(outputPath, lines);

            Console.WriteLine($"Extracted {lines.Count} paragraph(s) to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}