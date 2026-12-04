// Append a footer div with copyright text to Body and save the final HTML file.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            Aspose.Html.HTMLElement body = document.QuerySelector("body") as Aspose.Html.HTMLElement;
            if (body == null)
            {
                throw new InvalidOperationException("Body element not found in the HTML document.");
            }

            // Create a footer <div> element
            Aspose.Html.HTMLElement footerDiv = document.CreateElement("div") as Aspose.Html.HTMLElement;
            footerDiv.InnerHTML = "© 2026 My Company";

            // Append the footer to the body
            body.AppendChild(footerDiv);

            // Save the modified HTML document
            document.Save(outputPath);

            Console.WriteLine($"HTML file saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}