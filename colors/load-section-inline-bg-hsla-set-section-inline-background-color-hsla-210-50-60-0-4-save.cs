// Load section_inline_bg_hsla.html, set <section> inline background-color to hsla(210,50%,60%,0.4), save section_inline_bg_hsla.html.

using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "section_inline_bg_hsla.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><section>Content</section></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <section> element
            Aspose.Html.Collections.HTMLCollection sections = document.GetElementsByTagName("section");
            if (sections.Length == 0)
            {
                Console.WriteLine("No <section> element found in the document.");
                return;
            }
            Aspose.Html.HTMLElement section = (Aspose.Html.HTMLElement)sections[0];

            // Set inline background-color using HSLA
            section.Style.BackgroundColor = "hsla(210,50%,60%,0.4)";

            // Save the modified document back to the same file
            document.Save(inputPath);

            Console.WriteLine("Background color updated and document saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}