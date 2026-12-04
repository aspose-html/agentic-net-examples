// Use Document.QuerySelectorAll to locate all elements with style attribute containing "color:red" and change to blue.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><p style=\"color:red\">Red text</p><div style=\"font-size:12px; color:red;\">Another red</div></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("[style*='color:red']");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.SetProperty("color", "blue");
            }
            string outputPath = "output.html";
            document.Save(outputPath);
            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}