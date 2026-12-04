// Convert all relative image source URLs to absolute URLs based on the document’s base tag.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal HTML file with a base tag and relative image sources
            string inputPath = Path.Combine(Path.GetTempPath(), "sample.html");
            string outputPath = Path.Combine(Path.GetTempPath(), "sample_modified.html");
            string htmlContent = @"
<!DOCTYPE html>
<html>
<head>
    <base href='https://example.com/assets/' />
</head>
<body>
    <img src='images/pic1.png' alt='Pic 1' />
    <img src='../shared/pic2.jpg' alt='Pic 2' />
    <img src='https://already-absolute.com/img.png' alt='Absolute' />
</body>
</html>";
            File.WriteAllText(inputPath, htmlContent);

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Convert relative src URLs to absolute URLs based on the document's base URI
            for (int i = 0; i < images.Length; i++)
            {
                var imgElement = (Aspose.Html.HTMLElement)images[i];
                string src = imgElement.GetAttribute("src");
                if (!string.IsNullOrEmpty(src))
                {
                    // Resolve the URL against the document's base URI
                    var resolvedUrl = new Aspose.Html.Url(src, document.BaseURI);
                    // Update the src attribute with the absolute URL
                    imgElement.SetAttribute("src", resolvedUrl.Href);
                }
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Modified HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}