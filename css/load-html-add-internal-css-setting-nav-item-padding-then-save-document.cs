// Load HTML, add internal CSS setting .nav-item padding, then save the document.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string html = "<!DOCTYPE html><html><head></head><body><div class=\"nav-item\">Item</div></body></html>";
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");

                Aspose.Html.Dom.Element style = document.CreateElement("style");
                style.TextContent = ".nav-item { padding: 10px; }";

                Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)document.GetElementsByTagName("head")[0];
                head.AppendChild(style);

                string outputPath = "output.html";
                document.Save(outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}