// Load HTML, set inline margin 0 auto on container div, then save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "input.html";
            string outputPath = "output.html";

            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"container\">Content</div></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(htmlPath);
            var divs = document.GetElementsByTagName("div");
            if (divs.Length > 0)
            {
                var container = (Aspose.Html.HTMLElement)divs[0];
                container.Style.MarginTop = "0px";
                container.Style.MarginBottom = "0px";
                container.Style.MarginLeft = "auto";
                container.Style.MarginRight = "auto";
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}