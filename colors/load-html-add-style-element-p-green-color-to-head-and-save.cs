// Load an HTML file, add a <style> element with rule "p { color:#008000 }" to head, and save.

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
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><p>Hello</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var style = document.CreateElement("style");
            style.TextContent = "p { color:#008000 }";

            var headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length > 0)
            {
                var head = (Aspose.Html.Dom.Element)headCollection[0];
                head.AppendChild(style);
            }

            document.Save(outputPath);
            Console.WriteLine("HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}