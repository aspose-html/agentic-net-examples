// Change text color of all heading tags (h1‑h3) using a single internal CSS rule.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Heading 1</h1><h2>Heading 2</h2><h3>Heading 3</h3><p>Paragraph.</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "h1, h2, h3 { color: blue; }";

            Aspose.Html.Collections.HTMLCollection heads = document.GetElementsByTagName("head");
            if (heads.Length > 0)
            {
                Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)heads[0];
                head.AppendChild(style);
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