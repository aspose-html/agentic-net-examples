// Load a local HTML document, retrieve an element by ID 'main' using GetElementById and export its outer HTML to a file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "main_outer.html";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"main\"><p>Hello World</p></div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleContent);
            }

            // Load the local HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Retrieve the element with ID 'main'
            Aspose.Html.Dom.Element mainElement = document.GetElementById("main");
            if (mainElement == null)
            {
                System.Console.WriteLine("Element with ID 'main' not found.");
                return;
            }

            // Export its outer HTML to a file
            string outerHtml = mainElement.OuterHTML;
            System.IO.File.WriteAllText(outputPath, outerHtml);
            System.Console.WriteLine($"Outer HTML saved to '{outputPath}'.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}