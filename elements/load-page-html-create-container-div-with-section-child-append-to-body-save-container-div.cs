// Load page.html, create a container div with a section child, append to body, and save container_div.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "container_div.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the existing HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Create a container <div> element
            Aspose.Html.HTMLElement containerDiv = (Aspose.Html.HTMLElement)document.CreateElement("div");

            // Create a <section> child element
            Aspose.Html.HTMLElement section = (Aspose.Html.HTMLElement)document.CreateElement("section");

            // Build the hierarchy
            containerDiv.AppendChild(section);
            body.AppendChild(containerDiv);

            // Save the modified document to a new file
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}