// Append suffix text to all paragraph elements using GetElementsByTagName and save as paragraphs_appended.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><p>First paragraph.</p><p>Second paragraph.</p></body></html>";
            // Load document from inline HTML
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <p> elements
            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");

            // Append suffix text to each paragraph
            for (int i = 0; i < paragraphs.Length; i++)
            {
                var paragraph = (Aspose.Html.HTMLParagraphElement)paragraphs[i];
                Aspose.Html.Dom.Text suffixNode = document.CreateTextNode(" - appended");
                paragraph.AppendChild(suffixNode);
            }

            // Save the modified document
            string outputPath = "paragraphs_appended.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}