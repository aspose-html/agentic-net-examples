// Load body_internal_bg_hsla.html, remove inline background-color, insert internal CSS body { background-color: hsla(210,100%,85%,0.9); }, save body_internal_hsla.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "body_internal_bg_hsla.html";
            string outputPath = "body_internal_hsla.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body style=\"background-color: red;\">Hello World</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            var bodyCollection = (Aspose.Html.Collections.HTMLCollection)document.GetElementsByTagName("body");
            if (bodyCollection.Length == 0)
                throw new Exception("No <body> element found.");
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodyCollection[0];

            // Remove inline background-color style
            body.Style.RemoveProperty("background-color");

            // Create a <style> element with the desired CSS
            Aspose.Html.Dom.Element styleElementBase = document.CreateElement("style");
            Aspose.Html.HTMLElement styleElement = (Aspose.Html.HTMLElement)styleElementBase;
            styleElement.InnerHTML = "body { background-color: hsla(210,100%,85%,0.9); }";

            // Append the <style> element to the <head>
            var headCollection = (Aspose.Html.Collections.HTMLCollection)document.GetElementsByTagName("head");
            if (headCollection.Length == 0)
                throw new Exception("No <head> element found.");
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)headCollection[0];
            head.AppendChild(styleElement);

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}