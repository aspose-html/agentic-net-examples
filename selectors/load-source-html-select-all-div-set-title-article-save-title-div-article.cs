// Load source.html, select all div elements with QuerySelectorAll("div"), foreach element set attribute title to "Article", and save to title_div_article.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "title_div_article.html";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            var nodes = document.QuerySelectorAll("div");
            for (int i = 0; i < nodes.Length; i++)
            {
                var element = (Aspose.Html.Dom.Element)nodes[i];
                element.SetAttribute("title", "Article");
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}