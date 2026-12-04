// Load source.html, select all [type='text'] elements with QuerySelectorAll("[type='text']"), foreach element set attribute title to "Footer", and save to title_type_text_footer.html.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "title_type_text_footer.html";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            var elements = document.QuerySelectorAll("[type='text']");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.SetAttribute("title", "Footer");
            }
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}