// Load source.html, select all div elements with QuerySelectorAll("div"), foreach element set attribute title to "Section", and save to title_div_section.html.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "title_div_section.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<html><body><div>Sample</div><div>Another</div></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            var elements = document.QuerySelectorAll("div");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.SetAttribute("title", "Section");
            }
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}