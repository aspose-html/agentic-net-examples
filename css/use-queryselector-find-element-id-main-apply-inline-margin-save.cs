// Use QuerySelector to find element with id main, apply inline margin, and save.

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"main\">Hello World</div></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            Aspose.Html.Dom.Element element = document.QuerySelector("#main");
            if (element != null)
            {
                element.SetAttribute("style", "margin:20px;");
            }
            document.Save("output.html");
            System.Console.WriteLine("Document saved to output.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}