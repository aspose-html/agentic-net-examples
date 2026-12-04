// Extract the inner text of the body element from an HTML file and write to body.txt.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = "body.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>Hello, Aspose HTML!</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get the body element and extract its inner text
            HTMLElement body = document.Body;
            string bodyText = body.TextContent;

            // Write the extracted text to the output file
            File.WriteAllText(outputPath, bodyText);

            System.Console.WriteLine("Body text extracted and saved to '" + outputPath + "'.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}