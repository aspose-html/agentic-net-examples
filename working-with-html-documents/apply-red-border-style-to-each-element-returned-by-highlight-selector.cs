// Apply a red border style to each element returned by the highlight selector.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<html><head><style>.highlight {padding:5px;}</style></head><body><div class='highlight'>Item 1</div><p class='highlight'>Paragraph</p></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".highlight");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BorderStyle = "solid";
                element.Style.BorderColor = "red";
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}