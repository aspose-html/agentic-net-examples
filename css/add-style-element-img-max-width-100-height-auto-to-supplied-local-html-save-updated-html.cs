// In supplied local HTML, add a style element containing CSS rule img { max-width:100%; height:auto; } to apply styling to all images and save the updated HTML.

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
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var styleElement = (Aspose.Html.HTMLStyleElement)document.CreateElement("style");
            string css = "img { max-width:100%; height:auto; }";
            var textNode = document.CreateTextNode(css);
            styleElement.AppendChild(textNode);

            var head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (head == null)
            {
                head = (Aspose.Html.HTMLElement)document.CreateElement("head");
                document.DocumentElement.InsertBefore(head, document.Body);
            }
            head.AppendChild(styleElement);

            document.Save(outputPath);
            Console.WriteLine($"Updated HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}