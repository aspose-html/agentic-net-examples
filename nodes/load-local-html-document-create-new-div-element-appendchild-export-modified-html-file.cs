// Load a local HTML document, create a new div element with CreateElement, append it using AppendChild, and export the modified HTML to a file.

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
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Original content.</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Create a new <div> element
            Element newDivElement = document.CreateElement("div");
            // Cast to HTMLElement to set inner HTML or text
            HTMLElement newDiv = (HTMLElement)newDivElement;
            newDiv.InnerHTML = "Hello, Aspose!";

            // Get the <body> element
            HTMLCollection bodyCollection = document.GetElementsByTagName("body");
            if (bodyCollection.Length == 0)
                throw new Exception("Body element not found in the document.");

            Element body = (Element)bodyCollection[0];

            // Append the new <div> to the body
            body.AppendChild(newDiv);

            // Save the modified HTML to a file
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}