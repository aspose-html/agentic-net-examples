// Add a custom data attribute to list nodes indicating whether they are ordered or unordered.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();

            // Get the body element
            Aspose.Html.HTMLElement body = doc.Body;

            // Add a heading
            Aspose.Html.HTMLHeadingElement h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h1.SetAttribute("id", "title");
            h1.AppendChild(doc.CreateTextNode("Sample Document"));
            body.AppendChild(h1);

            // Add a subheading
            Aspose.Html.HTMLHeadingElement h2 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h2");
            h2.SetAttribute("id", "subtitle");
            h2.AppendChild(doc.CreateTextNode("Lists Example"));
            body.AppendChild(h2);

            // Create an unordered list
            Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");
            ul.SetAttribute("data-list-type", "unordered");

            // First list item
            Aspose.Html.HTMLElement li1 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            Aspose.Html.HTMLAnchorElement a1 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a1.SetAttribute("href", "https://example.com/item1");
            a1.AppendChild(doc.CreateTextNode("Item 1"));
            li1.AppendChild(a1);
            ul.AppendChild(li1);

            // Second list item
            Aspose.Html.HTMLElement li2 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            Aspose.Html.HTMLAnchorElement a2 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a2.SetAttribute("href", "https://example.com/item2");
            a2.AppendChild(doc.CreateTextNode("Item 2"));
            li2.AppendChild(a2);
            ul.AppendChild(li2);

            // Create an ordered list
            Aspose.Html.HTMLElement ol = (Aspose.Html.HTMLElement)doc.CreateElement("ol");
            ol.SetAttribute("data-list-type", "ordered");

            // First ordered list item
            Aspose.Html.HTMLElement li3 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            li3.AppendChild(doc.CreateTextNode("First"));
            ol.AppendChild(li3);

            // Second ordered list item
            Aspose.Html.HTMLElement li4 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            li4.AppendChild(doc.CreateTextNode("Second"));
            ol.AppendChild(li4);

            // Insert the unordered list before the first child of body, if any
            Aspose.Html.Dom.Node firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(ul, firstChild);
            else
                body.AppendChild(ul);

            // Append the ordered list after the unordered list
            body.AppendChild(ol);

            // Save the document
            string outputPath = "output.html";
            doc.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}