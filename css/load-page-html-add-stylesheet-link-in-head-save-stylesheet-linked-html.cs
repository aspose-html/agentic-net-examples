// Load page.html, add a stylesheet link to 'styles.css' in head, and save stylesheet_linked.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "stylesheet_linked.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get or create the <head> element
            var headCollection = document.GetElementsByTagName("head");
            Aspose.Html.HTMLElement head = null;
            if (headCollection.Length > 0)
            {
                head = (Aspose.Html.HTMLElement)headCollection[0];
            }
            else
            {
                // Create <head> if missing and insert it as the first child of <html>
                head = (Aspose.Html.HTMLElement)document.CreateElement("head");
                var htmlCollection = document.GetElementsByTagName("html");
                if (htmlCollection.Length > 0)
                {
                    var html = (Aspose.Html.HTMLElement)htmlCollection[0];
                    html.InsertBefore(head, html.FirstChild);
                }
            }

            // Create <link rel="stylesheet" href="styles.css">
            var link = (Aspose.Html.HTMLElement)document.CreateElement("link");
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", "styles.css");

            // Append the link element to the head
            head.AppendChild(link);

            // Save the modified document
            document.Save(outputPath);
            System.Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}