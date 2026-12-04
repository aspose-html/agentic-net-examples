// Load a local HTML file, extract main content using document.QuerySelector('main'), and save to main.txt.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = "main.txt";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><main><h1>Hello World</h1><p>This is the main content.</p></main></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the local file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select the <main> element
            Aspose.Html.Dom.Element mainElement = document.QuerySelector("main");

            // Extract text content (or empty string if not found)
            string mainContent = mainElement != null ? mainElement.TextContent : string.Empty;

            // Save the extracted content to a text file
            System.IO.File.WriteAllText(outputPath, mainContent);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}