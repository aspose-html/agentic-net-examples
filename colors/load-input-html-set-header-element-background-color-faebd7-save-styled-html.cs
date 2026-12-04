// Load input.html, set header element background color #FAEBD7 via SetAttribute, save styled.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            // Create a minimal input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><header>Header Content</header><p>Paragraph.</p></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get the first <header> element
            HTMLCollection headers = document.GetElementsByTagName("header");
            if (headers.Length > 0)
            {
                Node headerNode = headers[0];
                // Cast to Element to access SetAttribute
                Element headerElement = headerNode as Element;
                if (headerElement != null)
                {
                    // Set background color via style attribute
                    headerElement.SetAttribute("style", "background-color:#FAEBD7;");
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Styled HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}