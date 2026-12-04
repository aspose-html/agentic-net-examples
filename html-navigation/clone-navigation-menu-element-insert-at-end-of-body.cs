// Clone a navigation menu element and insert the clone at the end of the body.

using System;
using System.Linq;
using Aspose.Html;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a navigation menu
            string htmlContent = "<html><head><title>Sample</title></head><body>" +
                                 "<nav id='menu'><ul><li>Home</li><li>About</li></ul></nav>" +
                                 "</body></html>";

            // Load the HTML document from the string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find the navigation menu element
            var navElement = document.QuerySelector("nav") as Aspose.Html.HTMLElement;
            if (navElement == null)
            {
                Console.WriteLine("Navigation element not found.");
                return;
            }

            // Clone the navigation element (deep clone)
            var clonedNav = (Aspose.Html.HTMLElement)navElement.CloneNode(true);

            // Get the body element
            var body = (Aspose.Html.HTMLElement)document.GetElementsByTagName("body").First();

            // Append the cloned navigation to the end of the body
            body.AppendChild(clonedNav);

            // Save the modified document
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            string outputPath = "output.html";
            document.Save(outputPath, options);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}