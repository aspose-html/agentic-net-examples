// Load source.html, set 'title' attribute on element with ID 'mainTitle' to 'Welcome', and save as result3.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "result3.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head></head><body><div id=\"mainTitle\"></div></body></html>";
                System.IO.File.WriteAllText(inputPath, minimalHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Dom.Element element = document.QuerySelector("#mainTitle");
            if (element != null)
            {
                element.SetAttribute("title", "Welcome");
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