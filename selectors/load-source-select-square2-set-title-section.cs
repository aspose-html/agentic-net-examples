// Load source.html, select all .square2 elements with QuerySelectorAll(".square2"), foreach element set attribute title to "Section", and save to title_square2_section.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "title_square2_section.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div class='square2'>A</div><div class='square2'>B</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            var elements = document.QuerySelectorAll(".square2");

            for (int i = 0; i < elements.Length; i++)
            {
                Aspose.Html.HTMLElement element = elements[i] as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.SetAttribute("title", "Section");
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