// Load an HTML file, add a <style> element with rule "li { color:#FF1493 }" to head, and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><ul><li>Sample Item</li></ul></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            HTMLDocument document = new HTMLDocument(inputPath);

            Element style = document.CreateElement("style");
            style.TextContent = "li { color:#FF1493 }";

            HTMLElement head = document.QuerySelector("head") as HTMLElement;
            if (head == null)
            {
                head = document.CreateElement("head") as HTMLElement;
                HTMLElement htmlRoot = document.QuerySelector("html") as HTMLElement;
                if (htmlRoot != null)
                {
                    htmlRoot.InsertBefore(head, htmlRoot.FirstChild);
                }
            }

            head.AppendChild(style);

            document.Save(outputPath);

            Console.WriteLine("HTML file processed and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}