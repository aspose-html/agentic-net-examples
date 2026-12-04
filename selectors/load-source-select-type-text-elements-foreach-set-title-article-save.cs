// Load source.html, select all [type='text'] elements with QuerySelectorAll("[type='text']"), foreach element set attribute title to "Article", and save to title_type_text_article.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "title_type_text_article.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<!DOCTYPE html><html><body><input type='text' /><input type='password' /><input type='text' /></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            var nodes = document.QuerySelectorAll("[type='text']");
            for (int i = 0; i < nodes.Length; i++)
            {
                Aspose.Html.HTMLElement element = nodes[i] as Aspose.Html.HTMLElement;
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