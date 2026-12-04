// Load source.html, assign new markup '<section><h2>New Section</h2></section>' to document.Body.InnerHTML, and save as result20.html.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        string inputPath = "source.html";
        string outputPath = "result20.html";

        // Create a minimal source file if it does not exist
        if (!File.Exists(inputPath))
        {
            File.WriteAllText(inputPath, "<html><body><p>Original content</p></body></html>");
        }

        try
        {
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Replace body content with new markup
                document.Body.InnerHTML = "<section><h2>New Section</h2></section>";

                // Save the modified document
                document.Save(outputPath);
                Console.WriteLine("Document saved to " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}