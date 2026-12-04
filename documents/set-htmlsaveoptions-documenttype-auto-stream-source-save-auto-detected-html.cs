// Set HTMLSaveOptions.DocumentType to AUTO for a Stream source and save as auto_detected.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "auto_detected.html";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, World!</p></body></html>");
            }

            using (Stream stream = File.OpenRead(inputPath))
            {
                // Load HTML document from stream with a base URI
                HTMLDocument document = new HTMLDocument(stream, "about:blank");

                // Configure HTML save options to auto-detect document type
                HTMLSaveOptions saveOptions = new HTMLSaveOptions();
                saveOptions.DocumentType = HTMLSaveOptions.AUTO;

                // Save the document with the specified options
                document.Save(outputPath, saveOptions);
            }

            Console.WriteLine("Document saved successfully to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}