// Inline external CSS files into style tags within the HTML head for a self‑contained document.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define file paths
            string baseDir = Path.Combine(Path.GetTempPath(), "AsposeHtmlExample");
            Directory.CreateDirectory(baseDir);
            string htmlPath = Path.Combine(baseDir, "input.html");
            string cssPath = Path.Combine(baseDir, "styles.css");
            string outputPath = Path.Combine(baseDir, "output.html");

            // Create sample CSS file
            string cssContent = "body { background-color: #e5f3fd; } h1 { color: #336699; }";
            File.WriteAllText(cssPath, cssContent);

            // Create sample HTML file referencing the external CSS
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8' />
    <title>Sample</title>
    <link rel='stylesheet' href='styles.css' />
</head>
<body>
    <h1>Hello, Aspose.HTML!</h1>
    <p>This is a sample page.</p>
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Get the <head> element
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];

            // Collect <link rel='stylesheet'> elements
            Aspose.Html.Collections.HTMLCollection linkCollection = document.GetElementsByTagName("link");
            List<Aspose.Html.HTMLElement> linksToInline = new List<Aspose.Html.HTMLElement>();
            foreach (Aspose.Html.Dom.Node node in linkCollection)
            {
                Aspose.Html.HTMLElement link = node as Aspose.Html.HTMLElement;
                if (link != null && string.Equals(link.GetAttribute("rel"), "stylesheet", StringComparison.OrdinalIgnoreCase))
                {
                    linksToInline.Add(link);
                }
            }

            // Inline each external CSS file
            foreach (Aspose.Html.HTMLElement link in linksToInline)
            {
                string href = link.GetAttribute("href");
                if (string.IsNullOrEmpty(href))
                    continue;

                // Resolve the CSS file path relative to the HTML file
                string cssFilePath = Path.Combine(Path.GetDirectoryName(htmlPath), href);
                if (!File.Exists(cssFilePath))
                    continue;

                string externalCss = File.ReadAllText(cssFilePath);

                // Create a <style> element with the CSS content
                Aspose.Html.HTMLElement style = (Aspose.Html.HTMLElement)document.CreateElement("style");
                style.TextContent = externalCss;

                // Append the style to <head> and remove the original <link>
                head.AppendChild(style);
                link.ParentNode.RemoveChild(link);
            }

            // Save the self‑contained HTML document
            document.Save(outputPath);

            Console.WriteLine("HTML document with inlined CSS saved to:");
            Console.WriteLine(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}