// Load a local HTML document, select all sections with QuerySelectorAll('section'), remove each using RemoveChild, and save the number of removed sections.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                                    "<section>Section 1</section>" +
                                    "<div><section>Section 2</section></div>" +
                                    "<p>Paragraph</p>" +
                                    "</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all <section> elements
            Aspose.Html.Collections.NodeList sections = document.QuerySelectorAll("section");

            // Remove each section element and count removals
            int removedCount = 0;
            for (int i = sections.Length - 1; i >= 0; i--)
            {
                Aspose.Html.Dom.Node section = sections[i];
                if (section.ParentNode != null)
                {
                    section.ParentNode.RemoveChild(section);
                    removedCount++;
                }
            }

            // Save the modified document
            document.Save(outputPath);

            // Output the number of removed sections
            System.Console.WriteLine($"Removed sections: {removedCount}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}