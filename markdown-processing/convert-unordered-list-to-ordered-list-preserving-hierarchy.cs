// Convert an unordered list of items into an ordered list while preserving list hierarchy.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with unordered list
            string htmlContent = "<html><body><ul><li>Item 1</li><li>Item 2<ul><li>Subitem 1</li></ul></li></ul></body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find all <ul> elements
            Aspose.Html.Collections.NodeList ulElements = document.QuerySelectorAll("ul");

            // Replace each <ul> with <ol>, processing from deepest to outermost
            for (int i = ulElements.Length - 1; i >= 0; i--)
            {
                var ul = (Aspose.Html.HTMLElement)ulElements[i];
                var ol = (Aspose.Html.HTMLElement)document.CreateElement("ol");

                // Move all child nodes from <ul> to <ol>
                while (ul.FirstChild != null)
                {
                    var child = ul.FirstChild;
                    ul.RemoveChild(child);
                    ol.AppendChild(child);
                }

                // Replace <ul> with the new <ol> in the DOM
                var parent = ul.ParentNode;
                parent.ReplaceChild(ol, ul);
            }

            // Prepare output folder and file path
            string outputFolder = "Output";
            if (!System.IO.Directory.Exists(outputFolder))
                System.IO.Directory.CreateDirectory(outputFolder);
            string outputPath = System.IO.Path.Combine(outputFolder, "result.html");

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Conversion completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}