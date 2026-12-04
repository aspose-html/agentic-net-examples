// Load html_locate_section_border_rgba.html, locate first <section>, set border-style solid and inline border-color rgba(0,0,255,0.5), save html_locate_section_border_rgba.html.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string filePath = "html_locate_section_border_rgba.html";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(filePath);
            Aspose.Html.Collections.HTMLCollection sections = document.GetElementsByTagName("section");
            if (sections.Length > 0)
            {
                Aspose.Html.HTMLElement section = (Aspose.Html.HTMLElement)sections[0];
                section.Style.BorderStyle = "solid";
                section.Style.BorderColor = "rgba(0,0,255,0.5)";
            }
            document.Save(filePath);
            Console.WriteLine("HTML file updated successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}