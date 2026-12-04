// Load page.html, create a ul with id 'list' and three li children, append to body, and save list_created.html.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "list_created.html";

            // Create a minimal input file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>");
            }

            // Load the existing HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Create a <ul> element with id="list"
            Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)document.CreateElement("ul");
            ul.SetAttribute("id", "list");
            body.AppendChild(ul);

            // Add three <li> items
            string[] items = new string[] { "Item 1", "Item 2", "Item 3" };
            foreach (string itemText in items)
            {
                Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)document.CreateElement("li");
                Aspose.Html.Dom.Text textNode = document.CreateTextNode(itemText);
                li.AppendChild(textNode);
                ul.AppendChild(li);
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}