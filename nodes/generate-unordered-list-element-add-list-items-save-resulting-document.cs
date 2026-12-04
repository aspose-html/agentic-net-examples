// Generate an unordered list element, add list items, and save the resulting document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.html";

            var doc = new Aspose.Html.HTMLDocument();
            var body = doc.Body;

            var ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            var li1 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            var a1 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a1.SetAttribute("href", "https://example.com/item1");
            a1.AppendChild(doc.CreateTextNode("Item 1"));
            li1.AppendChild(a1);
            ul.AppendChild(li1);

            var li2 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            var a2 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a2.SetAttribute("href", "https://example.com/item2");
            a2.AppendChild(doc.CreateTextNode("Item 2"));
            li2.AppendChild(a2);
            ul.AppendChild(li2);

            var firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(ul, firstChild);
            else
                body.AppendChild(ul);

            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}