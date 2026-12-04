// Load source.html, select all [type='text'] elements with QuerySelectorAll("[type='text']"), cast each match to HTMLElement and set Style.BackgroundColor to blue, and save to style_type_text_blue.html.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_type_text_blue.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><input type='text' value='sample'><input type='password'><input type='text' value='another'></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("[type='text']");

            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "blue";
            }

            document.Save(outputPath);
            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}