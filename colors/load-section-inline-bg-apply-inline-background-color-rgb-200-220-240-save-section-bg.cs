// Load section_inline_bg.html, apply inline background-color rgb(200,220,240) to <section>, save section_bg.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "section_inline_bg.html";
            string outputPath = "section_bg.html";

            // Create a minimal input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<html><body><section>Sample Content</section></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <section> element
            Aspose.Html.Collections.HTMLCollection sections = document.GetElementsByTagName("section");
            if (sections.Length > 0)
            {
                Aspose.Html.HTMLElement section = (Aspose.Html.HTMLElement)sections[0];
                // Apply inline background color
                section.Style.BackgroundColor = "rgb(200,220,240)";
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Document saved successfully to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}