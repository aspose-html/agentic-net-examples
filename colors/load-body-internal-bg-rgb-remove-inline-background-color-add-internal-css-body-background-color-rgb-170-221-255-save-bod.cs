// Load body_internal_bg_rgb.html, remove inline background-color, add internal CSS body { background-color: rgb(170,221,255); }, save body_internal_rgb.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "body_internal_bg_rgb.html";
            string outputPath = "body_internal_rgb.html";

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            Aspose.Html.Collections.HTMLCollection bodies = document.GetElementsByTagName("body");
            if (bodies.Length == 0)
                throw new InvalidOperationException("No <body> element found.");

            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodies[0];

            // Remove inline background-color style
            body.Style.RemoveProperty("background-color");

            // Get the <head> element (create if missing)
            Aspose.Html.Collections.HTMLCollection heads = document.GetElementsByTagName("head");
            Aspose.Html.HTMLElement head;
            if (heads.Length == 0)
            {
                head = (Aspose.Html.HTMLElement)document.CreateElement("head");
                Aspose.Html.HTMLElement htmlRoot = (Aspose.Html.HTMLElement)document.DocumentElement;
                htmlRoot.InsertBefore(head, htmlRoot.FirstChild);
            }
            else
            {
                head = (Aspose.Html.HTMLElement)heads[0];
            }

            // Create a <style> element with internal CSS
            Aspose.Html.HTMLElement styleElement = (Aspose.Html.HTMLElement)document.CreateElement("style");
            styleElement.TextContent = "body { background-color: rgb(170,221,255); }";

            // Append the style element to the head
            head.AppendChild(styleElement);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}