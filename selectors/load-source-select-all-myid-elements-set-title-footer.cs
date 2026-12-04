// Load source.html, select all #myId elements with QuerySelectorAll("#myId"), foreach element set attribute title to "Footer", and save to title_myId_footer.html.

namespace MyApp
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "source.html";
                string outputPath = "title_myId_footer.html";
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
                var nodes = document.QuerySelectorAll("#myId");
                for (int i = 0; i < nodes.Length; i++)
                {
                    Aspose.Html.HTMLElement element = nodes[i] as Aspose.Html.HTMLElement;
                    if (element != null)
                    {
                        element.SetAttribute("title", "Footer");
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
}