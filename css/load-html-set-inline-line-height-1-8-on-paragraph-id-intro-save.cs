// Load HTML, set inline line-height 1.8 on paragraph with id intro, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><p id=\"intro\">Hello World</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");
            for (int i = 0; i < paragraphs.Length; i++)
            {
                var paragraph = (Aspose.Html.HTMLParagraphElement)paragraphs[i];
                string id = paragraph.GetAttribute("id");
                if (id == "intro")
                {
                    paragraph.SetAttribute("style", "line-height:1.8;");
                    break;
                }
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}