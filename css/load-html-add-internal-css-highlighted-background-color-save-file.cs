// Load HTML, add internal CSS for .highlighted background color, then save file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p class='highlighted'>Hello</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var head = (Aspose.Html.Dom.Element)document.GetElementsByTagName("head")[0];
            var style = document.CreateElement("style");
            style.TextContent = ".highlighted { background-color: yellow; }";
            head.AppendChild(style);

            document.Save(outputPath);
            Console.WriteLine($"HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}