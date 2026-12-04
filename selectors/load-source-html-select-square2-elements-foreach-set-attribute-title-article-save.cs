// Load source.html, select all .square2 elements with QuerySelectorAll(".square2"), foreach element set attribute title to "Article", and save to title_square2_article.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><head><title>Sample</title></head><body><div class='square2'>One</div><div class='square2'>Two</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".square2");

            for (int i = 0; i < elements.Length; i++)
            {
                Aspose.Html.HTMLElement element = elements[i] as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.SetAttribute("title", "Article");
                }
            }

            string outputPath = "title_square2_article.html";
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}