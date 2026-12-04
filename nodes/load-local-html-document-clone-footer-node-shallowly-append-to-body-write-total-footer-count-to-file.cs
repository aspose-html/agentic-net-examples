// Load a local HTML document, clone a footer node shallowly, append it to the body, and write the total footer count to a file.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "footerCount.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><footer>Original Footer</footer></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the local HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Find the first <footer> element
            HTMLElement footer = document.QuerySelector("footer") as HTMLElement;

            if (footer != null)
            {
                // Shallow clone the footer node
                HTMLElement clonedFooter = footer.CloneNode(false) as HTMLElement;

                // Append the cloned footer to the body
                document.Body.AppendChild(clonedFooter);
            }

            // Count all <footer> elements in the document
            Aspose.Html.Collections.NodeList footers = document.QuerySelectorAll("footer");
            int footerCount = footers.Length;

            // Write the count to a file
            File.WriteAllText(outputPath, footerCount.ToString());

            Console.WriteLine("Footer count written to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}