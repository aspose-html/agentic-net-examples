// Load a local HTML document, create a DocumentFragment, add three list items, append the fragment to an unordered list, and write the list's HTML to a file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "input.html";
            string outputPath = "list.html";

            // Ensure the input HTML file exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><ul id=\"mylist\"></ul></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            var doc = new Aspose.Html.HTMLDocument(inputPath);

            // Get the unordered list element by its ID
            var ul = (Aspose.Html.HTMLElement)doc.GetElementById("mylist");
            if (ul == null)
                throw new InvalidOperationException("Unordered list with id 'mylist' not found.");

            // Create a document fragment
            var fragment = doc.CreateDocumentFragment();

            // Add three list items to the fragment
            for (int i = 1; i <= 3; i++)
            {
                var li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                li.AppendChild(doc.CreateTextNode($"Item {i}"));
                fragment.AppendChild(li);
            }

            // Append the fragment to the unordered list
            ul.AppendChild(fragment);

            // Write the list's HTML to a file
            File.WriteAllText(outputPath, ul.OuterHTML);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}