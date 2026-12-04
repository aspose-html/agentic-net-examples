// Write CSS file with .title { text-align: center; }, link it in head, and save.

using System;
using System.IO;
using System.Text;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string cssPath = "styles.css";
            string htmlPath = "output.html";

            // Write CSS file
            string cssContent = ".title { text-align: center; }";
            File.WriteAllText(cssPath, cssContent, Encoding.UTF8);

            // Create HTML content
            string htmlContent = "<!DOCTYPE html><html><head></head><body><h1 class=\"title\">Hello World</h1></body></html>";

            // Load HTML document from string (use two-argument constructor)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Ensure <head> element exists
            Aspose.Html.HTMLElement head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (head == null)
            {
                head = document.CreateElement("head") as Aspose.Html.HTMLElement;
                document.DocumentElement.InsertBefore(head, document.Body);
            }

            // Create <link> element for CSS
            Aspose.Html.HTMLElement link = document.CreateElement("link") as Aspose.Html.HTMLElement;
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", cssPath);

            // Append the link to head
            head.AppendChild(link);

            // Save the HTML document
            document.Save(htmlPath);

            Console.WriteLine("HTML saved at " + Path.GetFullPath(htmlPath));
            Console.WriteLine("CSS saved at " + Path.GetFullPath(cssPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}