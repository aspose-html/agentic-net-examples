// Load HTML, set inline Arial font-family on first list item, then save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><ul><li>Item 1</li><li>Item 2</li></ul></body></html>";
            string outputPath = "output.html";

            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the first <li> element
            var liCollection = (Aspose.Html.Collections.HTMLCollection)document.GetElementsByTagName("li");
            if (liCollection.Length > 0)
            {
                var firstLi = (Aspose.Html.HTMLElement)liCollection[0];
                // Set inline Arial font-family
                firstLi.SetAttribute("style", "font-family:Arial;");
            }

            // Save the modified HTML
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}