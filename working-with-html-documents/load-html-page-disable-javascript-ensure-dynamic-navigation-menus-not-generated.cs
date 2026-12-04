// Load an HTML page, disable JavaScript, and ensure dynamic navigation menus are not generated.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string url = "https://example.com";
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            configuration.Security = Aspose.Html.Sandbox.None; // Disable JavaScript execution

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url, configuration))
            {
                string html = document.DocumentElement != null ? document.DocumentElement.OuterHTML : string.Empty;
                System.Console.WriteLine(html);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}