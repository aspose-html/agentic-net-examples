// Iterate over the returned SVG collection.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content containing SVG elements
            string htmlContent = @"
                <html>
                    <body>
                        <svg width='100' height='100'><circle cx='50' cy='50' r='40' stroke='green' fill='yellow' /></svg>
                        <svg width='200' height='200'><rect width='150' height='150' style='fill:blue;stroke:pink;stroke-width:5;' /></svg>
                    </body>
                </html>";

            // Load the HTML document from the inline content
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Get all SVG elements
            HTMLCollection svgs = document.GetElementsByTagName("svg");

            // Iterate over the SVG collection
            for (int i = 0; i < svgs.Length; i++)
            {
                // Cast the node to Element to access OuterHTML
                Element element = svgs[i] as Element;
                if (element != null)
                {
                    string fileName = $"{i}.svg";
                    File.WriteAllText(fileName, element.OuterHTML);
                    Console.WriteLine($"Saved SVG #{i} to '{fileName}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}