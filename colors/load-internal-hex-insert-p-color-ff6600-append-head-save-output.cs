// Load internal_hex.html, insert style rule for p { color: #ff6600; }, append to head, save output.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "internal_hex.html";
            string outputPath = "output.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<!DOCTYPE html><html><head></head><body><p>Hello</p></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var style = document.CreateElement("style");
            var styleElement = (Aspose.Html.HTMLElement)style;
            styleElement.InnerHTML = "p { color: #ff6600; }";

            var heads = document.GetElementsByTagName("head");
            if (heads.Length > 0)
            {
                var head = (Aspose.Html.Dom.Element)heads[0];
                head.AppendChild(style);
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