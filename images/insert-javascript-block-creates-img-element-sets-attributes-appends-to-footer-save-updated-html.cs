// In supplied local HTML, insert a JavaScript block that creates an <img> element, sets attributes, and appends it to the footer and save the updated HTML.

using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input HTML file
            string inputPath = "input.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<footer></footer>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <footer> element
            var footer = (Aspose.Html.HTMLElement)document.GetElementsByTagName("footer").First();

            // Create a <script> element with JavaScript code
            var script = (Aspose.Html.HTMLElement)document.CreateElement("script");
            script.SetAttribute("type", "text/javascript");
            script.InnerHTML = @"
var img = document.createElement('img');
img.setAttribute('src', 'image.png');
img.setAttribute('alt', 'Sample Image');
img.setAttribute('width', '200');
img.setAttribute('height', '100');
document.querySelector('footer').appendChild(img);
";

            // Append the script to the document body
            var body = document.Body;
            body.AppendChild(script);

            // Save the modified HTML
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.DocumentType = Aspose.Html.Saving.HTMLSaveOptions.HTML;
            string outputPath = "output.html";
            document.Save(outputPath, options);

            Console.WriteLine($"HTML updated and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}