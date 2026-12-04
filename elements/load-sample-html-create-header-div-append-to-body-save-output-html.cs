// Load sample.html, create a div with id 'header', append to body, and save output.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample.html if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Create a div with id 'header'
            Aspose.Html.HTMLElement headerDiv = (Aspose.Html.HTMLElement)document.CreateElement("div");
            headerDiv.SetAttribute("id", "header");

            // Append the div to the body
            body.AppendChild(headerDiv);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}