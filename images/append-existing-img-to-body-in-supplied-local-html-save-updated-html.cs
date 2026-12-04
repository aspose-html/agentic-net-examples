// In supplied local HTML, append the existing img element to the body using AppendChild and save the updated HTML.

using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<p>Hello, World!</p>
<img src=""image.png"" alt=""Sample Image"" />
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            var bodyCollection = document.GetElementsByTagName("body");
            var body = (Aspose.Html.HTMLElement)bodyCollection[0];

            // Get the existing <img> element
            var imgCollection = document.GetElementsByTagName("img");
            var img = (Aspose.Html.Dom.Element)imgCollection[0];

            // Append the <img> element to the body (moves it if already present)
            body.AppendChild(img);

            // Prepare HTML save options
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            saveOptions.DocumentType = Aspose.Html.Saving.HTMLSaveOptions.HTML; // Save as HTML

            // Save the updated document
            document.Save(outputPath, saveOptions);

            Console.WriteLine($"HTML document saved successfully to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}