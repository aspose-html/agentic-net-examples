// Load source.html, select all .square2 elements with QuerySelectorAll(".square2"), foreach element set attribute title to "Header", and save to title_square2_header.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "title_square2_header.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div class='square2'>Box1</div><div class='square2'>Box2</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".square2");

            for (int i = 0; i < elements.Length; i++)
            {
                Aspose.Html.HTMLElement element = elements[i] as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.SetAttribute("title", "Header");
                }
            }

            document.Save(outputPath);
            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}