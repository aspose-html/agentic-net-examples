// Create an HTML document, add an ordered list with nested items, and export to HTML preserving hierarchy.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";

            // Create a new HTML document
            var doc = new Aspose.Html.HTMLDocument();

            // Create the ordered list element
            var ol = (Aspose.Html.HTMLElement)doc.CreateElement("ol");

            // First list item
            var li1 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            li1.AppendChild(doc.CreateTextNode("Item 1"));
            ol.AppendChild(li1);

            // Second list item with a nested ordered list
            var li2 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            li2.AppendChild(doc.CreateTextNode("Item 2"));

            var nestedOl = (Aspose.Html.HTMLElement)doc.CreateElement("ol");

            var nestedLi1 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            nestedLi1.AppendChild(doc.CreateTextNode("Subitem 2.1"));
            nestedOl.AppendChild(nestedLi1);

            var nestedLi2 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            nestedLi2.AppendChild(doc.CreateTextNode("Subitem 2.2"));
            nestedOl.AppendChild(nestedLi2);

            li2.AppendChild(nestedOl);
            ol.AppendChild(li2);

            // Insert the list into the body
            var body = doc.Body;
            var firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(ol, firstChild);
            else
                body.AppendChild(ol);

            // Save the document preserving hierarchy
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}