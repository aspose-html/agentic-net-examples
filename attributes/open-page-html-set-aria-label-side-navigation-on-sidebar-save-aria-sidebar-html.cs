// Open page.html, set aria-label='Side navigation' on sidebar, and save aria_sidebar.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "aria_sidebar.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"sidebar\">Content</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath);
            var sidebar = doc.GetElementById("sidebar");
            if (sidebar != null)
            {
                sidebar.SetAttribute("aria-label", "Side navigation");
            }

            doc.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}