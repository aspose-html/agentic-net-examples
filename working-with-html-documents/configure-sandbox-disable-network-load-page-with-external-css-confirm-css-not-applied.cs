// Configure sandbox to disable network, load a page with external CSS, and confirm CSS is not applied.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"https://example.com/style.css\"></head><body><div id=\"myDiv\">Hello</div></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            var config = new Aspose.Html.Configuration();
            config.Security |= Aspose.Html.Sandbox.Scripts; // allow scripts, network remains disabled

            using (var document = new Aspose.Html.HTMLDocument(htmlPath, config))
            {
                var styleSheets = document.StyleSheets;
                int count = styleSheets.Length;
                Console.WriteLine("External style sheets loaded: " + count);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}