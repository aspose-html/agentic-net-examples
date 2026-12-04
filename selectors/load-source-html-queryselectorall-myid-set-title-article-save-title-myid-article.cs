// Load source.html, select all #myId elements with QuerySelectorAll("#myId"), foreach element set attribute title to "Article", and save to title_myId_article.html.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "title_myId_article.html";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            var nodes = document.QuerySelectorAll("#myId");

            for (int i = 0; i < nodes.Length; i++)
            {
                var element = nodes[i] as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    element.SetAttribute("title", "Article");
                }
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}