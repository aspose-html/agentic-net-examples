// Load page.html, set class 'text' on all paragraph elements, and save paragraphs_classed.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "paragraphs_classed.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<html><body><p>Sample</p></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");

            for (int i = 0; i < paragraphs.Length; i++)
            {
                Aspose.Html.Dom.Element para = paragraphs[i] as Aspose.Html.Dom.Element;
                if (para != null)
                {
                    para.SetAttribute("class", "text");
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