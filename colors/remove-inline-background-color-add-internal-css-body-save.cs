// Load body_remove_inline_bg.html, remove inline background-color from <body>, add internal CSS body { background-color: rgba(255,0,0,0.5); }, save body_remove_inline_bg.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "body_remove_inline_bg.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body style=\"background-color:#ffffff;\">Sample content</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            Aspose.Html.Collections.HTMLCollection bodies = document.GetElementsByTagName("body");
            if (bodies.Length > 0)
            {
                Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodies[0];
                // Remove inline background-color style
                body.Style.RemoveProperty("background-color");
            }

            // Create a <style> element with internal CSS
            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "body { background-color: rgba(255,0,0,0.5); }";

            // Append the style element to <head>
            Aspose.Html.Collections.HTMLCollection heads = document.GetElementsByTagName("head");
            if (heads.Length > 0)
            {
                Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)heads[0];
                head.AppendChild(style);
            }

            // Save the modified document back to the same file
            document.Save(inputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}