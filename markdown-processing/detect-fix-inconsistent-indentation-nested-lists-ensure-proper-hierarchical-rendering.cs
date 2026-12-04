// Detect and fix inconsistent indentation in nested lists to ensure proper hierarchical rendering.

using System;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with an incorrectly placed <li> (not inside a <ul> or <ol>)
            string htmlContent = @"
                <html>
                <body>
                    <ul>
                        <li>Item 1</li>
                        <li>Item 2</li>
                    </ul>
                    <li>Orphan item</li>
                    <ol>
                        <li>Ordered 1</li>
                        <li>Ordered 2</li>
                    </ol>
                </body>
                </html>";

            // Load the HTML document from the string (base URI is a placeholder)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all <li> elements
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("li");

            foreach (Aspose.Html.Dom.Node node in elements)
            {
                var li = node as Aspose.Html.HTMLElement;
                if (li == null)
                    continue;

                var parent = li.ParentNode;
                // Check if the parent is a <ul> or <ol>
                bool parentIsList = parent is Aspose.Html.HTMLUListElement || parent is Aspose.Html.HTMLOListElement;
                if (!parentIsList)
                {
                    // Create a new <ul> element to wrap the orphan <li>
                    var ul = (Aspose.Html.HTMLUListElement)document.CreateElement("ul");

                    // Insert the new <ul> before the orphan <li>
                    var parentNode = parent as Aspose.Html.Dom.Node;
                    if (parentNode != null)
                    {
                        parentNode.InsertBefore(ul, li);
                        // Move the <li> inside the new <ul>
                        ul.AppendChild(li);
                    }
                }
            }

            // Save the corrected HTML to a file
            string outputPath = "corrected.html";
            document.Save(outputPath);
            Console.WriteLine($"HTML document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}