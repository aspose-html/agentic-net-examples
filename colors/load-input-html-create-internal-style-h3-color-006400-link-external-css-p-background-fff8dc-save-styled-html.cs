// Load input.html, create internal style with h3 { color:#006400; } and link external external.css defining p background #FFF8DC, save styled.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string inputPath = "input.html";
            string cssPath = "external.css";
            string outputPath = "styled.html";

            // Create minimal input HTML if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
@"<!DOCTYPE html>
<html>
<head>
    <title>Sample</title>
</head>
<body>
    <h3>Header</h3>
    <p>Paragraph</p>
</body>
</html>");
            }

            // Create minimal external CSS if it does not exist
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "p { background:#FFF8DC; }");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <head> element
            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)headCollection[0];

            // Create internal <style> element
            Aspose.Html.Dom.Element style = (Aspose.Html.Dom.Element)document.CreateElement("style");
            style.TextContent = "h3 { color:#006400; }";
            head.AppendChild(style);

            // Create external <link> element
            Aspose.Html.Dom.Element link = (Aspose.Html.Dom.Element)document.CreateElement("link");
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", cssPath);
            head.AppendChild(link);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Styled HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}