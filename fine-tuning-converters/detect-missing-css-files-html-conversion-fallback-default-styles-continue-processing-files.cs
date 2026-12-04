// Detect missing CSS files during HTML conversion, fallback to default styles, and continue processing remaining files.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            string missingCssPath = "missing.css";
            string defaultCssPath = "default.css";
            string outputPath = "output.xps";

            // Create a minimal HTML file that references a missing CSS file
            if (!File.Exists(htmlPath))
            {
                string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <link rel=""stylesheet"" href=""missing.css"">
    <title>Test</title>
</head>
<body>
    <h1>Hello World</h1>
    <p>This is a test.</p>
</body>
</html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Create a default CSS file to use as fallback
            if (!File.Exists(defaultCssPath))
            {
                string defaultCss = "body { background-color: #f0f0f0; }";
                File.WriteAllText(defaultCssPath, defaultCss);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Base directory for resolving relative paths
            string baseDir = Path.GetDirectoryName(Path.GetFullPath(htmlPath));

            // Iterate over <link rel=""stylesheet""> elements
            HTMLCollection links = document.GetElementsByTagName("link");
            for (int i = 0; i < links.Length; i++)
            {
                Element linkElement = links[i] as Element;
                if (linkElement == null)
                    continue;

                string rel = linkElement.GetAttribute("rel");
                if (!string.Equals(rel, "stylesheet", StringComparison.OrdinalIgnoreCase))
                    continue;

                string href = linkElement.GetAttribute("href");
                if (string.IsNullOrEmpty(href))
                    continue;

                string cssFullPath = Path.IsPathRooted(href) ? href : Path.Combine(baseDir, href);
                if (!File.Exists(cssFullPath))
                {
                    // Missing CSS detected – replace the link with default CSS
                    linkElement.ParentNode.RemoveChild(linkElement);

                    // Create a <style> element with default CSS content
                    HTMLElement styleElement = (HTMLElement)document.CreateElement("style");
                    string defaultCssContent = File.ReadAllText(defaultCssPath);
                    styleElement.TextContent = defaultCssContent;
                    document.Body.AppendChild(styleElement);
                }
            }

            // Convert the (potentially modified) document to XPS
            XpsSaveOptions options = new XpsSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}