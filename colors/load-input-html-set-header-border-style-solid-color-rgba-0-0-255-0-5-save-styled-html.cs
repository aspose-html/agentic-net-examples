// Load input.html, set element with id header border style solid and border color rgba(0,0,255,0.5), save styled.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            // Create a minimal input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<div id=""header"">Header Content</div>
<p>Some other content.</p>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the element with id 'header'
            Aspose.Html.HTMLElement header = null;
            var allElements = document.GetElementsByTagName("*");
            for (int i = 0; i < allElements.Length; i++)
            {
                var element = (Aspose.Html.HTMLElement)allElements[i];
                if (element.Id == "header")
                {
                    header = element;
                    break;
                }
            }

            if (header != null)
            {
                // Apply border style and color
                header.Style.BorderStyle = "solid";
                header.Style.BorderColor = "rgba(0,0,255,0.5)";
            }
            else
            {
                Console.WriteLine("Element with id 'header' not found.");
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Styled HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}