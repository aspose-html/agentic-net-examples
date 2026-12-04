// Identify and list all external script source URLs for dependency analysis in the document.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input HTML file path
            string inputPath = "sample.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample</title>
    <script src=""https://cdn.example.com/lib.js""></script>
    <script src=""https://analytics.example.org/track.js""></script>
    <script>console.log('inline script');</script>
</head>
<body>
    <h1>Hello World</h1>
</body>
</html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <script> elements
            Aspose.Html.Collections.HTMLCollection scriptElements = document.GetElementsByTagName("script");

            // Iterate and output external script src URLs
            for (int i = 0; i < scriptElements.Length; i++)
            {
                Aspose.Html.Dom.Element scriptElement = (Aspose.Html.Dom.Element)scriptElements[i];
                string src = scriptElement.GetAttribute("src");
                if (!string.IsNullOrEmpty(src))
                {
                    System.Console.WriteLine(src);
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}