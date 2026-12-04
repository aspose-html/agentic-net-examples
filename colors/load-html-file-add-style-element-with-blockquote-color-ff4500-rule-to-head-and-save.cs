// Load an HTML file, add a <style> element with rule "blockquote { color:#FF4500 }" to head, and save.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><blockquote>Sample</blockquote></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var style = document.CreateElement("style");
            style.TextContent = "blockquote { color:#FF4500 }";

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