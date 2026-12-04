// Load page.html, append a ul with id 'nav-list' to nav, and save nav_ul.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><nav></nav></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var navCollection = document.GetElementsByTagName("nav");
            if (navCollection.Length > 0)
            {
                var nav = (Aspose.Html.HTMLElement)navCollection[0];
                var ul = (Aspose.Html.HTMLElement)document.CreateElement("ul");
                ul.SetAttribute("id", "nav-list");
                nav.AppendChild(ul);
            }

            string outputPath = "nav_ul.html";
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}