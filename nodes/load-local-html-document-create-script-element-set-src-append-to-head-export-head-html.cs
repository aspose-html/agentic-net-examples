// Load a local HTML document, create a new script element with CreateElement('script'), set its src attribute, append to head, and export the head's HTML.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input HTML file path
            string inputPath = "sample.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello</p></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Load the local HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <head> element
            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)headCollection[0];

            // Create a new <script> element
            Aspose.Html.HTMLElement script = (Aspose.Html.HTMLElement)document.CreateElement("script");
            script.SetAttribute("src", "https://example.com/script.js");

            // Append the script element to the head
            head.AppendChild(script);

            // Export the head's HTML and print it
            string headHtml = head.OuterHTML;
            Console.WriteLine(headHtml);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}