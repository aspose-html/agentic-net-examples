// Load a local HTML document, create a new meta charset element, set its content, append to head, and export the head's HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string inputPath = "sample.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello</p></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the local HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get the <head> element
            HTMLHeadElement head = document.QuerySelector("head") as HTMLHeadElement;
            if (head == null)
            {
                // Create <head> if missing and insert before <body>
                head = document.CreateElement("head") as HTMLHeadElement;
                document.DocumentElement.InsertBefore(head, document.Body);
            }

            // Create a new <meta charset="UTF-8"> element
            HTMLMetaElement meta = document.CreateElement("meta") as HTMLMetaElement;
            meta.SetAttribute("charset", "UTF-8");

            // Append the meta element to the head
            head.AppendChild(meta);

            // Export the head's HTML
            string headHtml = head.OuterHTML;
            Console.WriteLine("Modified <head> HTML:");
            Console.WriteLine(headHtml);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}