// Load page.html, set footer innerHTML to copyright notice, and save footer_updated.html.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "footer_updated.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><footer></footer></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <footer> element
            Aspose.Html.Collections.HTMLCollection footers = document.GetElementsByTagName("footer");
            if (footers.Length > 0)
            {
                Aspose.Html.HTMLElement footer = (Aspose.Html.HTMLElement)footers[0];
                footer.InnerHTML = "© 2026 My Company";
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}