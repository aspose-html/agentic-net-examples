// Open page.html, insert a li with text 'Home' before first child of nav, and save nav_item_inserted.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "nav_item_inserted.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><nav><ul><li>Existing</li></ul></nav></body></html>");
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <nav> element
            Aspose.Html.Collections.HTMLCollection navCollection = document.GetElementsByTagName("nav");
            if (navCollection.Length == 0)
                throw new InvalidOperationException("No <nav> element found in the document.");

            var nav = (Aspose.Html.HTMLElement)navCollection[0];

            // Create new <li> element with text 'Home'
            var newLi = (Aspose.Html.HTMLElement)document.CreateElement("li");
            var textNode = document.CreateTextNode("Home");
            newLi.AppendChild(textNode);

            // Insert the new <li> before the first child of <nav>
            var firstChild = nav.FirstChild;
            if (firstChild != null)
                nav.InsertBefore(newLi, firstChild);
            else
                nav.AppendChild(newLi);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}