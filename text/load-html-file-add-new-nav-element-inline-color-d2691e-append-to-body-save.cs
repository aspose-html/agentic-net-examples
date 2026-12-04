// Load an HTML file, add a new <nav> element with inline color #D2691E, append to body, and save.

using System;
using System.IO;
using System.Linq;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get the <body> element
            HTMLElement body = (HTMLElement)Enumerable.First(document.GetElementsByTagName("body"));

            // Create a new <nav> element
            HTMLElement nav = (HTMLElement)document.CreateElement("nav");
            nav.Style.Color = "#D2691E";
            nav.TextContent = "Navigation";

            // Append the <nav> element to the body
            body.AppendChild(nav);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}