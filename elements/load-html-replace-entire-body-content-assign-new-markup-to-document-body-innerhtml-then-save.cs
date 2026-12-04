// Load HTML, replace entire body content by assigning new markup to document.Body.InnerHTML, then save.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Original content.</p></body></html>";
            string outputPath = "output.html";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)document.Body;
            body.InnerHTML = "<h1>Replaced Body</h1><p>This is the new body content.</p>";

            document.Save(outputPath);
            Console.WriteLine("HTML document saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}