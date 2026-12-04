// Load an HTML document, extract Body.InnerHTML, and save to body.html.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "body.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Get the body element
                HTMLElement body = (HTMLElement)document.Body;

                // Extract InnerHTML of the body
                string bodyHtml = body.InnerHTML;

                // Save the extracted HTML to a new file
                File.WriteAllText(outputPath, bodyHtml);
            }

            Console.WriteLine("Body content extracted and saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}