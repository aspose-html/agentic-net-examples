// Load a local HTML document, create a style element with @font-face rule, append to head, and write the style's CSS to a file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputCssPath = "style.css";
            string outputHtmlPath = "modified.html";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head></head><body></body></html>";
                System.IO.File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the local HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a <style> element with an @font-face rule
            var styleElement = (Aspose.Html.HTMLStyleElement)document.CreateElement("style");
            string css = "@font-face { font-family: 'MyFont'; src: url('myfont.woff2') format('woff2'); }";
            styleElement.TextContent = css;

            // Get the <head> element, or create it if missing
            var head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (head == null)
            {
                head = (Aspose.Html.HTMLElement)document.CreateElement("head");
                var body = document.QuerySelector("body") as Aspose.Html.HTMLElement;
                if (body != null)
                {
                    document.DocumentElement.InsertBefore(head, body);
                }
                else
                {
                    document.DocumentElement.AppendChild(head);
                }
            }

            // Append the style element to the head
            head.AppendChild(styleElement);

            // Write the CSS content to a separate file
            System.IO.File.WriteAllText(outputCssPath, css);

            // Save the modified HTML document (optional)
            document.Save(outputHtmlPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}