// Load document.html, find element id 'nav', create a ul with role 'navigation', append, and save result.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            const string inputPath = "document.html";
            const string outputPath = "result.html";

            // Create a minimal input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"nav\"></div></body></html>";
                System.IO.File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the element with id 'nav'
            var navElement = document.GetElementById("nav") as Aspose.Html.HTMLElement;
            if (navElement != null)
            {
                // Create a <ul> element with role='navigation'
                var ulElement = (Aspose.Html.HTMLElement)document.CreateElement("ul");
                ulElement.SetAttribute("role", "navigation");

                // Append the <ul> to the nav element
                navElement.AppendChild(ulElement);
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}