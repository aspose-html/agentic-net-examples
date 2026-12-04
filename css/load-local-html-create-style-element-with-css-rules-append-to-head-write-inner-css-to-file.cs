// Load a local HTML document, create a style element with CSS rules, append to head, and write the style element's inner CSS to a file.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.html";
                string outputCssPath = "style.css";
                string outputHtmlPath = "modified.html";

                // Ensure sample HTML file exists
                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head></head><body><p>Hello</p></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                // Load HTML document
                var document = new Aspose.Html.HTMLDocument(inputPath);

                // Create style element with CSS rules
                var styleElement = (Aspose.Html.HTMLStyleElement)document.CreateElement("style");
                string css = "body { background-color: rgb(229, 243, 253); }";
                styleElement.TextContent = css;

                // Get or create <head> element
                var head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
                if (head == null)
                {
                    var newHead = (Aspose.Html.HTMLElement)document.CreateElement("head");
                    document.DocumentElement.InsertBefore(newHead, document.Body);
                    head = newHead;
                }

                // Append the style element to <head>
                head.AppendChild(styleElement);

                // Write the style element's inner CSS to a file
                System.IO.File.WriteAllText(outputCssPath, styleElement.TextContent);

                // Save the modified HTML document (optional)
                document.Save(outputHtmlPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}