// Write external CSS defining .grid { display: grid; gap: 10px; }, link, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create external CSS file
            string cssPath = "grid.css";
            string cssContent = ".grid { display: grid; gap: 10px; }";
            System.IO.File.WriteAllText(cssPath, cssContent);

            // Create HTML that links to the CSS
            string htmlPath = "grid.html";
            string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"" + cssPath + "\"></link></head><body><div class=\"grid\"><p>Item 1</p><p>Item 2</p></div></body></html>";

            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Save HTML file
            document.Save(htmlPath);

            Console.WriteLine("HTML and CSS files have been created successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}