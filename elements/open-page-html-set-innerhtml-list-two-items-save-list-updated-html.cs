// Open page.html, set innerHTML of element id 'list' to two list items, and save list_updated.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "list_updated.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><ul id=\"list\"></ul></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the element with id 'list' and set its innerHTML
            var listElement = document.GetElementById("list") as Aspose.Html.HTMLElement;
            if (listElement != null)
            {
                listElement.InnerHTML = "<li>Item 1</li><li>Item 2</li>";
            }

            // Save the updated document
            document.Save(outputPath);

            Console.WriteLine("Updated HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}