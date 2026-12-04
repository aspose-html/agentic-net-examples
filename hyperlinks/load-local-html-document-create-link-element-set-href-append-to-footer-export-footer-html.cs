// Load a local HTML document, create a new link element with CreateElement('a'), set href attribute, append to footer, and export the footer's HTML.

using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file path
            string inputPath = "sample.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><body><footer></footer></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the local HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <footer> element
            var footerCollection = document.GetElementsByTagName("footer");
            var footer = (Aspose.Html.HTMLElement)footerCollection.First();

            // Create a new <a> element
            var link = (Aspose.Html.HTMLElement)document.CreateElement("a");
            link.SetAttribute("href", "https://example.com");
            link.InnerHTML = "Visit Example";

            // Append the link to the footer
            footer.AppendChild(link);

            // Export the footer's HTML
            string footerHtml = footer.OuterHTML;
            Console.WriteLine(footerHtml);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}