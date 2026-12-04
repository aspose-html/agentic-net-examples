// Load a local HTML document, create a multiline text node with sample code, append to a pre element, and export the pre's content.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "pre_content.txt";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body><pre id=\"code\"></pre></body></html>";
                System.IO.File.WriteAllText(inputPath, html);
            }

            // Load the local HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <pre> element by its ID
            Aspose.Html.HTMLElement preElement = (Aspose.Html.HTMLElement)document.GetElementById("code");

            // Multiline sample code to insert
            string sampleCode = "int a = 10;\nConsole.WriteLine(a);\n// End of sample";

            // Create a text node with the sample code
            Aspose.Html.Dom.Text textNode = document.CreateTextNode(sampleCode);

            // Append the text node to the <pre> element
            preElement.AppendChild(textNode);

            // Export the <pre> element's content
            string preContent = preElement.InnerHTML;

            // Output the content to console and save to a file
            Console.WriteLine("Pre element content:");
            Console.WriteLine(preContent);
            System.IO.File.WriteAllText(outputPath, preContent);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}