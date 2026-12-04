// Load source.html, select all [type='text'] elements with QuerySelectorAll("[type='text']"), foreach element set attribute title to "Header", and save to title_type_text_header.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "title_type_text_header.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><body>" +
                    "<input type='text' />" +
                    "<input type='password' />" +
                    "<input type='text' />" +
                    "</body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            var elements = document.QuerySelectorAll("[type='text']");

            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.SetAttribute("title", "Header");
            }

            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}