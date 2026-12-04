// Access the document's SVG elements collection to iterate over all inline <svg> elements.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with inline SVG elements
            string htmlContent = @"
<html>
<body>
<h1>Sample Document</h1>
<svg width='100' height='100'>
    <circle cx='50' cy='50' r='40' stroke='green' fill='yellow' />
</svg>
<p>Some text here.</p>
<svg width='200' height='200'>
    <rect width='200' height='200' style='fill:blue;' />
</svg>
</body>
</html>";

            // Load the HTML content into an HTMLDocument
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all inline <svg> elements
            Aspose.Html.Collections.HTMLCollection svgs = document.GetElementsByTagName("svg");

            // Iterate over each SVG element and save its markup to a separate file
            for (int i = 0; i < svgs.Length; i++)
            {
                Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)svgs[i];
                string svgMarkup = svgElement.OuterHTML;
                string fileName = $"svg{i}.svg";

                File.WriteAllText(fileName, svgMarkup);
                Console.WriteLine($"Saved SVG element to '{fileName}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}