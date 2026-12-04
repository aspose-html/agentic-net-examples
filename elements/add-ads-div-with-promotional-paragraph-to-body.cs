// Open page.html, add an ads div with promotional paragraph to body, and save ads_div.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "ads_div.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var body = (Aspose.Html.HTMLElement)document.GetElementsByTagName("body")[0];

            var adsDiv = (Aspose.Html.HTMLElement)document.CreateElement("div");
            var paragraph = (Aspose.Html.HTMLElement)document.CreateElement("p");
            paragraph.InnerHTML = "Check out our latest offers!";

            adsDiv.AppendChild(paragraph);
            body.AppendChild(adsDiv);

            document.Save(outputPath);

            Console.WriteLine($"Ads div added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}