// Validate that ordered list numbers are sequential and correct any gaps after item removal.

using System;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with an ordered list
            string htmlContent = "<html><body><ol><li>Item 1</li><li>Item 2</li><li>Item 3</li></ol></body></html>";
            // Load the HTML document from the string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the first <ol> element
            HTMLCollection olCollection = document.GetElementsByTagName("ol");
            if (olCollection.Length == 0)
            {
                Console.WriteLine("No <ol> element found.");
                return;
            }
            HTMLElement olElement = (HTMLElement)olCollection[0];

            // Get the <li> items within the <ol>
            HTMLCollection liCollection = olElement.GetElementsByTagName("li");

            // Remove the second item (index 1) if it exists
            if (liCollection.Length > 1)
            {
                Node secondItem = liCollection[1];
                Node parent = secondItem.ParentNode;
                parent.RemoveChild(secondItem);
            }

            // Re-number the remaining <li> items sequentially
            for (int i = 0; i < liCollection.Length; i++)
            {
                HTMLElement li = (HTMLElement)liCollection[i];
                li.SetAttribute("value", (i + 1).ToString());
            }

            // Save the modified HTML to a file
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}