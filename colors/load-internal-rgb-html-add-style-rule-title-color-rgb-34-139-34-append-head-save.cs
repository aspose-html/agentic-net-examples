// Load internal_rgb.html, add style rule for .title { color: rgb(34,139,34); }, append to head, save internal_rgb.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "internal_rgb.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><h1 class=\"title\">Sample Title</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a <style> element with the desired CSS rule
            Aspose.Html.Dom.Element styleElement = document.CreateElement("style");
            Aspose.Html.HTMLElement styleHtmlElement = (Aspose.Html.HTMLElement)styleElement;
            styleHtmlElement.InnerHTML = ".title { color: rgb(34,139,34); }";

            // Append the style element to the <head>
            Aspose.Html.Collections.HTMLCollection heads = document.GetElementsByTagName("head");
            if (heads.Length > 0)
            {
                Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)heads[0];
                head.AppendChild(styleHtmlElement);
            }

            // Save the modified document back to the same file
            document.Save(inputPath);

            Console.WriteLine("Style rule added and file saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}