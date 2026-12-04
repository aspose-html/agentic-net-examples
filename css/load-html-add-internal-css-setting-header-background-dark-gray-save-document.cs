// Load HTML, add internal CSS setting header background to dark gray, then save document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><header>Header</header><p>Hello</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var headCollection = document.GetElementsByTagName("head");
            var head = (Aspose.Html.HTMLElement)headCollection[0];

            var style = (Aspose.Html.HTMLElement)document.CreateElement("style");
            style.TextContent = "header { background-color: darkgray; }";

            head.AppendChild(style);

            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}