// Load html_create_internal_a_color.html, create style element with a { color: DarkMagenta; }, add to head, save html_create_internal_a_color.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "html_create_internal_a_color.html";

            if (!System.IO.File.Exists(documentPath))
            {
                System.IO.File.WriteAllText(documentPath,
                    "<!DOCTYPE html><html><head></head><body><a href=\"#\">Link</a></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "a { color: DarkMagenta; }";

            Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)System.Linq.Enumerable.First(document.GetElementsByTagName("head"));
            head.AppendChild(style);

            document.Save(documentPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}