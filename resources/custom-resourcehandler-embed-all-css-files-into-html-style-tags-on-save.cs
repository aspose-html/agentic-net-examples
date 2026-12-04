// Use a custom ResourceHandler that embeds all CSS files directly into the HTML <style> tags during save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample CSS file
            string cssFilePath = "sample.css";
            File.WriteAllText(cssFilePath, "body { background-color: #f0f0f0; }");

            // Sample HTML content referencing the CSS file
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <link rel=""stylesheet"" href=""sample.css"">
</head>
<body>
    <p>Hello, Aspose.HTML!</p>
</body>
</html>";

            // Load HTML document from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find the <link> element that references the CSS file
            var links = document.GetElementsByTagName("link");
            for (int i = 0; i < links.Length; i++)
            {
                var link = links[i] as Aspose.Html.HTMLElement;
                if (link != null && link.GetAttribute("href") == "sample.css")
                {
                    // Read CSS content from the file
                    string cssContent = File.ReadAllText(cssFilePath);

                    // Create a <style> element with the CSS content
                    Aspose.Html.Dom.Element styleElement = document.CreateElement("style");
                    styleElement.TextContent = cssContent;

                    // Replace the <link> element with the <style> element
                    var parent = link.ParentNode;
                    if (parent != null)
                    {
                        parent.ReplaceChild(styleElement, link);
                    }
                    break;
                }
            }

            // Save the final HTML with embedded CSS to a file
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"HTML saved with embedded CSS to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}