// Load body_inline_bg_rgba.html, apply inline background-color rgba(250,250,250,0.9) to <body>, save body_bg_rgba.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "body_inline_bg_rgba.html";
            string outputPath = "body_bg_rgba.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>Content</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var bodies = document.GetElementsByTagName("body");
            if (bodies.Length > 0)
            {
                var body = (Aspose.Html.HTMLElement)bodies[0];
                body.Style.SetProperty("background-color", "rgba(250,250,250,0.9)", string.Empty);
            }

            document.Save(outputPath);
            Console.WriteLine("Saved modified HTML to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}