// Load source.html, select all div elements with QuerySelectorAll("div"), foreach element set attribute style to "background-color:blue;", and save to setstyle_div_blue.html.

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
                System.IO.File.WriteAllText(inputPath,
                    "<html><body><div>Sample</div><p>Paragraph</p><div>Another</div></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("div");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "blue";
            }

            document.Save("setstyle_div_blue.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}