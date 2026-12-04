// Load an HTML file, add a new <footer> element with inline color #2F4F4F, append to body, and save.

using System;
using System.IO;
using Aspose.Html;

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
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get the <body> element
            Aspose.Html.Collections.HTMLCollection bodies = document.GetElementsByTagName("body");
            if (bodies.Length == 0)
                throw new Exception("Body element not found.");
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodies[0];

            // Create a new <footer> element
            Aspose.Html.HTMLElement footer = (Aspose.Html.HTMLElement)document.CreateElement("footer");
            // Set inline color style
            footer.SetAttribute("style", "color:#2F4F4F;");

            // Append the footer to the body
            body.AppendChild(footer);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}