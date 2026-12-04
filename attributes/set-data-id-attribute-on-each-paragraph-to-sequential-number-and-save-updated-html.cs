// Set data-id attribute on each paragraph to its sequential number and save the updated HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><p>First paragraph.</p><p>Second paragraph.</p><p>Third paragraph.</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var paragraphs = document.GetElementsByTagName("p");
            for (int i = 0; i < paragraphs.Length; i++)
            {
                var paragraph = (Aspose.Html.HTMLParagraphElement)paragraphs[i];
                paragraph.SetAttribute("data-id", (i + 1).ToString());
            }

            string outputPath = "updated.html";
            document.Save(outputPath);
            Console.WriteLine("Updated HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}