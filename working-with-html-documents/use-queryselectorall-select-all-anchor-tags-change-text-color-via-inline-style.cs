// Use QuerySelectorAll to select all anchor tags and change their text color via inline style.

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><a href='https://example.com'>Link1</a><a>Link2</a></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("a");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.SetProperty("color", "red");
            }
            string outputPath = "output.html";
            document.Save(outputPath);
            System.Console.WriteLine($"Modified HTML saved to {outputPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}