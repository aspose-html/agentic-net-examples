// Load body_inline_bg_hex.html, apply inline background-color #fafafa to <body>, save body_bg_hex.html.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "body_inline_bg_hex.html";
            string outputPath = "body_bg_hex.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>Sample content</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.HTMLElement body = document.QuerySelector("body") as Aspose.Html.HTMLElement;
            if (body != null)
            {
                body.SetAttribute("style", "background-color:#fafafa;");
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