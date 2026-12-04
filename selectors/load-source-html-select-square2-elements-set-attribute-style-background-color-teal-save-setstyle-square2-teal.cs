// Load source.html, select all .square2 elements with QuerySelectorAll(".square2"), foreach element set attribute style to "background-color:teal;", and save to setstyle_square2_teal.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_square2_teal.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><head></head><body>" +
                                    "<div class='square2'>Box1</div>" +
                                    "<div class='square2'>Box2</div>" +
                                    "<div class='other'>No change</div>" +
                                    "</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".square2");

            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "teal";
            }

            document.Save(outputPath);
            Console.WriteLine("Modified HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}