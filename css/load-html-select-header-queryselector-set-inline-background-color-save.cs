// Load HTML, select .header via QuerySelector, set inline background color, and save.

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><div class='header'>Header</div></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");
            Aspose.Html.Dom.Element element = document.QuerySelector(".header");
            if (element != null)
            {
                ((Aspose.Html.HTMLElement)element).Style.BackgroundColor = "red";
            }
            document.Save("output.html");
            System.Console.WriteLine("HTML saved to output.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}