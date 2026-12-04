// Create an empty HTMLDocument, add a style element with CSS rules, and save as style.html.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                System.String html = "<!DOCTYPE html><html><head></head><body></body></html>";
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");
                Aspose.Html.Dom.Element style = document.CreateElement("style");
                style.TextContent = "body { background-color: #f0f0f0; }";
                Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];
                head.AppendChild(style);
                document.Save("style.html");
                System.Console.WriteLine("HTML file saved as style.html");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}