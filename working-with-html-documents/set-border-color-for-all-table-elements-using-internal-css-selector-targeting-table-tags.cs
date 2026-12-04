// Set border-color for all table elements using an internal CSS selector targeting table tags.

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head></head><body><table><tr><td>Cell</td></tr></table></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var styleElement = (Aspose.Html.HTMLElement)document.CreateElement("style");
            styleElement.TextContent = "table { border-color: red; }";
            var headElement = (Aspose.Html.HTMLElement)document.QuerySelector("head");
            headElement.AppendChild(styleElement);
            document.Save("output.html");
            System.Console.WriteLine("HTML document saved to output.html with table border-color set.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}