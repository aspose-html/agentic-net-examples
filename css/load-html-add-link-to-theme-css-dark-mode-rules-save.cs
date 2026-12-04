// Load HTML, add link element to theme.css with dark mode rules, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "input.html";
            string savePath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(documentPath))
            {
                System.IO.File.WriteAllText(documentPath,
                    "<!DOCTYPE html><html><head></head><body><p>Hello World</p></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            // Get the <head> element
            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)headCollection[0];

            // Create a <link> element for dark mode stylesheet
            Aspose.Html.Dom.Element link = document.CreateElement("link");
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", "theme.css");
            link.SetAttribute("media", "(prefers-color-scheme: dark)");

            // Append the link to the head
            head.AppendChild(link);

            // Save the modified document
            document.Save(savePath);

            System.Console.WriteLine("Document saved to: " + savePath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}