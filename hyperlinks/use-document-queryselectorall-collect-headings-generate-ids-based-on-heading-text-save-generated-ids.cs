// Use document.QuerySelectorAll to collect headings, generate IDs based on heading text, and save as generated_ids.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>First Heading</h1><h2>Second Heading</h2><h3>Third Heading</h3><p>Paragraph.</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");
            for (int i = 0; i < headings.Length; i++)
            {
                var element = (Aspose.Html.HTMLElement)headings[i];
                string id = element.TextContent.Trim().Replace(' ', '-').ToLower();
                if (!string.IsNullOrEmpty(id))
                {
                    element.SetAttribute("id", id);
                }
            }
            string outputPath = "generated_ids.html";
            document.Save(outputPath);
            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}