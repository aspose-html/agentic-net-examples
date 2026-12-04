// Load an HTML file, replace all double quotes in attribute values with single quotes, and save.

using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";
            string tempPath = "temp_loaded.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><a href=\"https://example.com\" title=\"Example\">Link</a></body></html>";
                File.WriteAllText(inputPath, sampleHtml, Encoding.UTF8);
            }

            // Load the HTML document from file
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Save the loaded document to a temporary file to obtain its markup
                document.Save(tempPath);
            }

            // Read the HTML markup as a string
            string htmlContent = File.ReadAllText(tempPath, Encoding.UTF8);

            // Replace double quotes in attribute values with single quotes
            // This pattern matches =\"value\" and replaces the surrounding quotes with single quotes
            string replacedHtml = Regex.Replace(htmlContent, "(=)\"([^\"]*?)\"", "$1'$2'");

            // Load the modified HTML content (inline) using the two‑argument constructor
            using (HTMLDocument modifiedDocument = new HTMLDocument(replacedHtml, "about:blank"))
            {
                // Save the result to the desired output file
                modifiedDocument.Save(outputPath);
            }

            // Clean up the temporary file
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }

            Console.WriteLine("Processing completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}