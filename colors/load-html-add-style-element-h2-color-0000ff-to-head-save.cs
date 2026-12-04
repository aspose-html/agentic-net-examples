// Load an HTML file, add a <style> element with rule "h2 { color:#0000FF }" to head, and save.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "input.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><h2>Sample</h2></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)headCollection[0];

            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "h2 { color:#0000FF }";

            head.AppendChild(style);

            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine("HTML file saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}