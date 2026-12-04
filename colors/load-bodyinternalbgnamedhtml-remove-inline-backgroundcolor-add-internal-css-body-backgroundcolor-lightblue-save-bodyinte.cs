// Load body_internal_bg_named.html, remove inline background-color, add internal CSS body { background-color: LightBlue; }, save body_internal_named.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "body_internal_bg_named.html";
            string outputPath = "body_internal_named.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body style=\"background-color: Red;\">Sample content</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)document.GetElementsByTagName("body")[0];
            // Remove inline background-color style
            body.Style.RemoveProperty("background-color");

            // Create a <style> element with internal CSS
            Aspose.Html.Dom.Element styleElement = document.CreateElement("style");
            ((Aspose.Html.HTMLElement)styleElement).InnerHTML = "body { background-color: LightBlue; }";

            // Append the <style> element to <head>
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];
            head.AppendChild(styleElement);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Document processed and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}