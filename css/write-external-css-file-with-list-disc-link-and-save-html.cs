// Write external CSS file with .list { list-style-type: disc; }, link it, and save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create external CSS file
            string cssContent = ".list { list-style-type: disc; }";
            string cssPath = "style.css";
            System.IO.File.WriteAllText(cssPath, cssContent);

            // Create HTML document with a base URI
            string htmlContent = "<!DOCTYPE html><html><head></head><body></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Add link to the external CSS
            var link = (Aspose.Html.HTMLElement)document.CreateElement("link");
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", cssPath);
            var head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];
            head.AppendChild(link);

            // Add a list that uses the CSS class
            var ul = (Aspose.Html.HTMLElement)document.CreateElement("ul");
            ul.SetAttribute("class", "list");
            ul.InnerHTML = "<li>Item 1</li><li>Item 2</li>";
            var body = (Aspose.Html.HTMLElement)document.GetElementsByTagName("body")[0];
            body.AppendChild(ul);

            // Save the HTML document
            string outputPath = "output.html";
            document.Save(outputPath);

            System.Console.WriteLine("HTML saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}