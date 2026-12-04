// Convert all uppercase tag names to lowercase to ensure HTML5 compliance throughout the document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<HTML><HEAD><TITLE>Sample</TITLE></HEAD><BODY><DIV>Content</DIV></BODY></HTML>";
            // Load HTML from string with a placeholder base URI
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all elements in the document
            Aspose.Html.Collections.NodeList nodes = document.QuerySelectorAll("*");
            for (int i = 0; i < nodes.Length; i++)
            {
                var element = (Aspose.Html.Dom.Element)nodes[i];
                string tag = element.TagName;
                if (tag != tag.ToLower())
                {
                    string lowerTag = tag.ToLower();

                    // Create a new element with the lowercase tag name
                    var newElement = document.CreateElement(lowerTag);

                    // Copy attributes
                    var attrs = element.Attributes;
                    for (int a = 0; a < attrs.Length; a++)
                    {
                        var attr = attrs[a];
                        newElement.SetAttribute(attr.Name, attr.Value);
                    }

                    // Move child nodes
                    while (element.FirstChild != null)
                    {
                        var child = element.FirstChild;
                        element.RemoveChild(child);
                        newElement.AppendChild(child);
                    }

                    // Replace the old element with the new one
                    var parent = element.ParentNode;
                    if (parent != null)
                    {
                        parent.ReplaceChild(newElement, element);
                    }
                }
            }

            // Output the transformed HTML
            string result = ((Aspose.Html.HTMLElement)document.DocumentElement).OuterHTML;
            Console.WriteLine(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}