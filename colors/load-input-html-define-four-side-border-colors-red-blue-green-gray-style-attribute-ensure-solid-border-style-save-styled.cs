// Load input.html, define four-side border colors red blue green gray in style attribute, ensure border style solid, save styled.html.

using System;
using System.IO;
using Aspose.Html;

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
                File.WriteAllText(inputPath, "<html><body><p>Hello, World!</p></body></html>");
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Apply border styles to the body element
            Aspose.Html.Dom.Element body = document.Body;
            body.SetAttribute("style",
                "border-top: solid red; " +
                "border-right: solid blue; " +
                "border-bottom: solid green; " +
                "border-left: solid gray;");

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Styled HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}