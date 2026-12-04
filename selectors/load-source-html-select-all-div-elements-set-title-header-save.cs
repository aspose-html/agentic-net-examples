// Load source.html, select all div elements with QuerySelectorAll("div"), foreach element set attribute title to "Header", and save to title_div_header.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            var document = new Aspose.Html.HTMLDocument("source.html");
            var elements = document.QuerySelectorAll("div");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.SetAttribute("title", "Header");
            }
            document.Save("title_div_header.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}