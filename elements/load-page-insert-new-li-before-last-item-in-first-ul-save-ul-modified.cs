// Load page.html, insert a new li before last item in first ul, and save ul_modified.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "ul_modified.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><ul><li>Item 1</li><li>Item 2</li></ul></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <ul> element
            var ulElement = (Aspose.Html.HTMLElement)document.QuerySelector("ul");
            if (ulElement == null)
                throw new InvalidOperationException("No <ul> element found in the document.");

            // Get the collection of <li> children
            var liCollection = ulElement.GetElementsByTagName("li");
            if (liCollection.Length == 0)
                throw new InvalidOperationException("The <ul> element does not contain any <li> items.");

            // Reference to the last <li> element
            var lastLi = (Aspose.Html.HTMLElement)liCollection[liCollection.Length - 1];

            // Create a new <li> element with text
            var newLi = (Aspose.Html.HTMLElement)document.CreateElement("li");
            var textNode = document.CreateTextNode("New Item");
            newLi.AppendChild(textNode);

            // Insert the new <li> before the last item
            ulElement.InsertBefore(newLi, lastLi);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}