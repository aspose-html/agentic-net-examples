// Load a local HTML document, clone a navigation bar node deeply, append it to the body, and write the new navigation bar's HTML to a file.

using System;
using System.IO;
using System.Linq;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string inputPath = "input.html";
            string outputPath = "cloned_nav.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><nav id=\"main\"><ul><li>Home</li><li>About</li></ul></nav></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)System.Linq.Enumerable.First(document.GetElementsByTagName("body"));

            // Find the first <nav> element
            Aspose.Html.HTMLElement nav = (Aspose.Html.HTMLElement)System.Linq.Enumerable.First(document.GetElementsByTagName("nav"));

            // Clone the navigation bar deeply
            Aspose.Html.HTMLElement clonedNav = (Aspose.Html.HTMLElement)nav.CloneNode(true);

            // Append the cloned navigation bar to the body
            body.AppendChild(clonedNav);

            // Write the cloned navigation bar's HTML to a file
            string navHtml = clonedNav.OuterHTML;
            File.WriteAllText(outputPath, navHtml);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}