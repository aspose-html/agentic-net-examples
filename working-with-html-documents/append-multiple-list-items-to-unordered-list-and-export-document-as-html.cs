// Append multiple list items to an unordered list element, then export the document as HTML.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Create a new HTML document
                var doc = new Aspose.Html.HTMLDocument();
                var body = doc.Body;

                // Create an unordered list element
                var ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

                // List items to add
                string[] items = { "Item 1", "Item 2", "Item 3" };

                // Append list items to the unordered list
                foreach (var text in items)
                {
                    var li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                    var textNode = doc.CreateTextNode(text);
                    li.AppendChild(textNode);
                    ul.AppendChild(li);
                }

                // Insert the list at the beginning of the body
                var firstChild = body.FirstChild;
                if (firstChild != null)
                {
                    body.InsertBefore(ul, firstChild);
                }
                else
                {
                    body.AppendChild(ul);
                }

                // Save the document as HTML
                string outputPath = "output.html";
                doc.Save(outputPath);
                System.Console.WriteLine($"HTML document saved to {outputPath}");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}