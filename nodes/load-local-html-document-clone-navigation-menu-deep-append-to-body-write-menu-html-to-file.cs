// Load a local HTML document, clone a navigation menu node deeply, append it to the body, and write the menu's HTML to a file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputMenuPath = "menu.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><nav id=\"main\"><ul><li>Home</li><li>About</li></ul></nav></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <nav> element
            Aspose.Html.Collections.HTMLCollection navCollection = document.GetElementsByTagName("nav");
            if (navCollection.Length == 0)
            {
                Console.WriteLine("No <nav> element found in the document.");
                return;
            }

            Aspose.Html.HTMLElement navElement = (Aspose.Html.HTMLElement)navCollection[0];

            // Deep clone the navigation menu node
            Aspose.Html.HTMLElement clonedNav = (Aspose.Html.HTMLElement)navElement.CloneNode(true);

            // Append the cloned menu to the body of the original document
            document.Body.AppendChild(clonedNav);

            // Create a new document containing only the cloned navigation menu
            Aspose.Html.HTMLDocument menuDocument = new Aspose.Html.HTMLDocument();
            // Clone again because the node is already attached to the original document
            menuDocument.Body.AppendChild(clonedNav.CloneNode(true));

            // Save the menu HTML to a separate file
            menuDocument.Save(outputMenuPath);

            Console.WriteLine("Navigation menu cloned and saved to: " + outputMenuPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}