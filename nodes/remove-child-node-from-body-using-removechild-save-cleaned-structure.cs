// Remove a child node from Body using RemoveChild and save as cleaned_structure.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "cleaned_structure.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p><div>Remove this div</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Get the body element
                Aspose.Html.HTMLElement body = document.Body;

                // Remove the first child node from the body (if any)
                Aspose.Html.Dom.Node child = body.FirstChild;
                if (child != null)
                {
                    body.RemoveChild(child);
                }

                // Save the modified document
                document.Save(outputPath);
            }

            Console.WriteLine("Child node removed and document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}