// Load HTML, set inline line-height 1.6 on all paragraph elements, then save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>First paragraph.</p><p>Second paragraph.</p></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");
            for (int i = 0; i < paragraphs.Length; i++)
            {
                Aspose.Html.Dom.Element paragraph = paragraphs[i];
                paragraph.SetAttribute("style", "line-height:1.6;");
            }

            string outputPath = "output.html";
            Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save(outputPath, saveOptions);

            Console.WriteLine("HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}