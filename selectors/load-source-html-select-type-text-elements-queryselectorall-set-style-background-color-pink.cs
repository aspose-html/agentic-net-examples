// Load source.html, select all [type='text'] elements with QuerySelectorAll("[type='text']"), foreach element set attribute style to "background-color:pink;", and save to setstyle_type_text_pink.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_type_text_pink.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><input type='text' value='sample'><input type='password' value='secret'></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("[type='text']");

            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "pink";
            }

            document.Save(outputPath);
            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}