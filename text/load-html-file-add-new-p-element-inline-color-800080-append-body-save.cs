// Load an HTML file, add a new <p> element with inline color #800080, append to body, and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Welcome</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            Aspose.Html.Collections.HTMLCollection bodyCollection = document.GetElementsByTagName("body");
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodyCollection[0];

            // Create a new <p> element
            Aspose.Html.HTMLElement paragraph = (Aspose.Html.HTMLElement)document.CreateElement("p");
            paragraph.InnerHTML = "This is a new paragraph.";
            paragraph.Style.Color = "#800080"; // Set inline text color

            // Append the new paragraph to the body
            body.AppendChild(paragraph);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"HTML file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}