// Add a missing DOCTYPE declaration at the beginning of the HTML file to ensure standards mode.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><head><title>Test</title></head><body><p>Hello</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Add DOCTYPE if missing
            if (document.Doctype == null)
            {
                // Create a standard HTML5 DOCTYPE
                Aspose.Html.Dom.DocumentType docType = document.CreateDocumentType("html", "", "", "");
                // Insert the DOCTYPE before the root element
                document.InsertBefore(docType, document.DocumentElement);
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}