// Load body_internal_bg_rgba.html, remove inline background-color, insert internal CSS body { background-color: rgba(170,221,255,0.8); }, save body_internal_rgba.html.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "body_internal_bg_rgba.html";
            string outputPath = "body_internal_rgba.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body style=\"background-color: #ff0000;\">Content</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            Aspose.Html.Collections.HTMLCollection bodyCollection = document.GetElementsByTagName("body");
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodyCollection[0];

            // Remove inline background-color style
            body.Style.RemoveProperty("background-color");

            // Create a <style> element with internal CSS
            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "body { background-color: rgba(170,221,255,0.8); }";

            // Append the <style> element to <head>
            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)headCollection[0];
            head.AppendChild(style);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}