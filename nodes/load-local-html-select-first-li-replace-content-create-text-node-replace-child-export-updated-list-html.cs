// Load a local HTML document, select the first list item with QuerySelector('li'), replace its content using CreateTextNode and ReplaceChild, and export the updated list HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><ul><li>Item 1</li><li>Item 2</li></ul></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select the first <li> element
            Aspose.Html.Dom.Element element = document.QuerySelector("li");
            Aspose.Html.HTMLElement li = element as Aspose.Html.HTMLElement;
            if (li == null)
                throw new Exception("No <li> element found.");

            // Create a new text node with replacement content
            Aspose.Html.Dom.Text newTextNode = document.CreateTextNode("Replaced item");

            // Replace the existing child (text node) with the new text node
            Node oldChild = li.FirstChild;
            if (oldChild == null)
                throw new Exception("The <li> element has no child to replace.");
            li.ReplaceChild(newTextNode, oldChild);

            // Save the updated document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}